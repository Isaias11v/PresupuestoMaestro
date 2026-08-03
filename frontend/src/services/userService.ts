import api from './api'
import type { AppRole } from '../stores/authStore'

export interface UserDto {
  id: number
  username: string
  displayName: string
  email: string
  role: string
  isActive: boolean
  createdAt: string
  lastLoginAt: string | null
  departmentId: number | null
  departmentName: string | null
}

export interface CreateUserPayload {
  username: string
  displayName: string
  email: string
  password: string
  role: number
  departmentId: number | null
}

export interface UpdateUserPayload {
  displayName: string
  email: string
  role: number
  isActive: boolean
  departmentId: number | null
  newPassword: string | null
}

export const userService = {
  async getAll(): Promise<UserDto[]> {
    const { data } = await api.get<UserDto[]>('/users')
    return data
  },

  async create(payload: CreateUserPayload): Promise<UserDto> {
    const { data } = await api.post<UserDto>('/users', payload)
    return data
  },

  async update(id: number, payload: UpdateUserPayload): Promise<void> {
    await api.put(`/users/${id}`, payload)
  },
}
