import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import api from '../services/api'

export type AppRole = 'admin' | 'autorizador' | 'capturador'

export interface AppUser {
  username: string
  displayName: string
  role: AppRole
  departmentId: number | null
  departmentName: string | null
}

interface LoginResponse {
  token: string
  username: string
  displayName: string
  role: string
  departmentId: number | null
  departmentName: string | null
}

export const useAuthStore = defineStore('auth', () => {
  const currentUser = ref<AppUser | null>(null)
  const loginError  = ref('')

  const isAuthenticated = computed(() => currentUser.value !== null)
  const isAdmin         = computed(() => currentUser.value?.role === 'admin')
  const isAutorizador   = computed(() => currentUser.value?.role === 'autorizador')
  const isCapturador    = computed(() => currentUser.value?.role === 'capturador')
  const userRole        = computed(() => currentUser.value?.role ?? null)

  async function login(username: string, password: string): Promise<boolean> {
    loginError.value = ''
    try {
      const { data } = await api.post<LoginResponse>('/auth/login', { username, password })

      const user: AppUser = {
        username:       data.username,
        displayName:    data.displayName,
        role:           data.role as AppRole,
        departmentId:   data.departmentId,
        departmentName: data.departmentName,
      }

      currentUser.value = user
      localStorage.setItem('pm_token',   data.token)
      localStorage.setItem('pm_session', JSON.stringify(user))

      api.defaults.headers.common['Authorization'] = `Bearer ${data.token}`
      return true
    } catch (err: any) {
      loginError.value = err?.response?.data?.mensaje ?? 'Error al iniciar sesión.'
      return false
    }
  }

  function logout() {
    currentUser.value = null
    localStorage.removeItem('pm_token')
    localStorage.removeItem('pm_session')
    delete api.defaults.headers.common['Authorization']
  }

  function restoreSession(): boolean {
    const token   = localStorage.getItem('pm_token')
    const session = localStorage.getItem('pm_session')
    if (!token || !session) return false
    try {
      currentUser.value = JSON.parse(session) as AppUser
      api.defaults.headers.common['Authorization'] = `Bearer ${token}`
      return true
    } catch {
      logout()
      return false
    }
  }

  return {
    currentUser,
    loginError,
    isAuthenticated,
    isAdmin,
    isAutorizador,
    isCapturador,
    userRole,
    login,
    logout,
    restoreSession,
  }
})
