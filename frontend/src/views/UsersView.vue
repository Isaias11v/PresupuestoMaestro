<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import ModalDialog from '../components/ModalDialog.vue'
import { userService, type UserDto } from '../services/userService'
import { departmentService, type Department } from '../services/departmentService'

// ── State ───────────────────────────────────────────────────
const users       = ref<UserDto[]>([])
const departments = ref<Department[]>([])
const loading     = ref(true)
const searchQuery = ref('')
const showModal   = ref(false)
const isEditing   = ref(false)
const saving      = ref(false)
const toast       = ref<{ message: string; type: 'success' | 'error' } | null>(null)

const ROLES = [
  { value: 1, label: 'Admin',       color: 'amber' },
  { value: 2, label: 'Autorizador', color: 'sky'   },
  { value: 3, label: 'Capturador',  color: 'emerald'},
]

const emptyForm = () => ({
  username:     '',
  displayName:  '',
  email:        '',
  password:     '',
  role:         3,        // Capturador por defecto
  isActive:     true,
  departmentId: null as number | null,
  newPassword:  '',
})

const form = ref(emptyForm())
let editingId: number | null = null

// ── Computed ────────────────────────────────────────────────
const filtered = computed(() => {
  const q = searchQuery.value.toLowerCase().trim()
  if (!q) return users.value
  return users.value.filter(u =>
    u.username.toLowerCase().includes(q) ||
    u.displayName.toLowerCase().includes(q) ||
    u.email.toLowerCase().includes(q) ||
    u.role.toLowerCase().includes(q)
  )
})

// ── Methods ─────────────────────────────────────────────────
async function load() {
  loading.value = true
  try {
    ;[users.value, departments.value] = await Promise.all([
      userService.getAll(),
      departmentService.getAll(),
    ])
  } catch {
    showToast('Error al cargar los datos.', 'error')
  } finally {
    loading.value = false
  }
}

function openCreate() {
  isEditing.value = false
  editingId = null
  form.value = emptyForm()
  showModal.value = true
}

function openEdit(user: UserDto) {
  isEditing.value = true
  editingId = user.id
  form.value = {
    username:     user.username,
    displayName:  user.displayName,
    email:        user.email,
    password:     '',
    role:         ROLES.find(r => r.label.toLowerCase() === user.role)?.value ?? 3,
    isActive:     user.isActive,
    departmentId: user.departmentId,
    newPassword:  '',
  }
  showModal.value = true
}

async function handleSave() {
  saving.value = true
  try {
    if (isEditing.value && editingId !== null) {
      await userService.update(editingId, {
        displayName:  form.value.displayName,
        email:        form.value.email,
        role:         form.value.role,
        isActive:     form.value.isActive,
        departmentId: form.value.departmentId,
        newPassword:  form.value.newPassword || null,
      })
      showToast('Usuario actualizado.', 'success')
    } else {
      await userService.create({
        username:     form.value.username,
        displayName:  form.value.displayName,
        email:        form.value.email,
        password:     form.value.password,
        role:         form.value.role,
        departmentId: form.value.departmentId,
      })
      showToast('Usuario creado.', 'success')
    }
    showModal.value = false
    await load()
  } catch (err: any) {
    showToast(err?.response?.data?.mensaje ?? 'Error al guardar.', 'error')
  } finally {
    saving.value = false
  }
}

function roleLabel(role: string) {
  return ROLES.find(r => r.label.toLowerCase() === role)?.label ?? role
}

function roleColor(role: string) {
  return ROLES.find(r => r.label.toLowerCase() === role)?.color ?? 'slate'
}

function showToast(message: string, type: 'success' | 'error') {
  toast.value = { message, type }
  setTimeout(() => (toast.value = null), 3500)
}

onMounted(load)
</script>

<template>
  <div class="p-6 space-y-6">
    <!-- Header -->
    <div class="flex items-center justify-between">
      <div>
        <h1 class="text-2xl font-bold text-white">Usuarios</h1>
        <p class="text-slate-400 text-sm mt-1">Gestión de accesos y roles del sistema</p>
      </div>
      <button
        @click="openCreate"
        class="flex items-center gap-2 px-4 py-2 bg-indigo-600 hover:bg-indigo-500 text-white rounded-lg text-sm font-medium transition-colors"
      >
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
        </svg>
        Nuevo Usuario
      </button>
    </div>

    <!-- Buscador -->
    <div class="relative">
      <svg class="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
      </svg>
      <input
        v-model="searchQuery"
        type="text"
        placeholder="Buscar por usuario, nombre, correo o rol..."
        class="w-full pl-10 pr-4 py-2.5 bg-slate-800 border border-slate-700 rounded-lg text-slate-200 placeholder-slate-500 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
      />
    </div>

    <!-- Tabla -->
    <div class="bg-slate-800 rounded-xl border border-slate-700 overflow-hidden">
      <div v-if="loading" class="flex items-center justify-center py-16">
        <svg class="animate-spin w-6 h-6 text-indigo-400" fill="none" viewBox="0 0 24 24">
          <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
          <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z" />
        </svg>
        <span class="ml-3 text-slate-400">Cargando...</span>
      </div>

      <table v-else class="w-full text-sm">
        <thead>
          <tr class="border-b border-slate-700 text-slate-400 text-xs uppercase tracking-wider">
            <th class="text-left px-6 py-3">Usuario</th>
            <th class="text-left px-6 py-3">Correo</th>
            <th class="text-left px-6 py-3">Rol</th>
            <th class="text-left px-6 py-3">Departamento</th>
            <th class="text-left px-6 py-3">Estado</th>
            <th class="text-left px-6 py-3">Último acceso</th>
            <th class="text-right px-6 py-3">Acciones</th>
          </tr>
        </thead>
        <tbody class="divide-y divide-slate-700">
          <tr v-if="filtered.length === 0">
            <td colspan="7" class="text-center py-10 text-slate-500">
              {{ searchQuery ? 'Sin resultados.' : 'No hay usuarios registrados.' }}
            </td>
          </tr>
          <tr v-for="user in filtered" :key="user.id" class="hover:bg-slate-750 transition-colors">
            <td class="px-6 py-4">
              <div class="flex items-center gap-3">
                <div class="w-8 h-8 rounded-full bg-indigo-600 flex items-center justify-center text-white text-xs font-bold">
                  {{ user.displayName.slice(0,2).toUpperCase() }}
                </div>
                <div>
                  <p class="text-slate-200 font-medium">{{ user.displayName }}</p>
                  <p class="text-slate-500 text-xs">@{{ user.username }}</p>
                </div>
              </div>
            </td>
            <td class="px-6 py-4 text-slate-300">{{ user.email }}</td>
            <td class="px-6 py-4">
              <span
                class="inline-flex px-2 py-0.5 rounded-full text-xs font-medium ring-1"
                :class="{
                  'bg-amber-500/10 text-amber-400 ring-amber-500/20':   roleColor(user.role) === 'amber',
                  'bg-sky-500/10 text-sky-400 ring-sky-500/20':         roleColor(user.role) === 'sky',
                  'bg-emerald-500/10 text-emerald-400 ring-emerald-500/20': roleColor(user.role) === 'emerald',
                }"
              >
                {{ roleLabel(user.role) }}
              </span>
            </td>
            <td class="px-6 py-4 text-slate-400">{{ user.departmentName ?? '—' }}</td>
            <td class="px-6 py-4">
              <span
                class="inline-flex px-2 py-0.5 rounded-full text-xs font-medium ring-1"
                :class="user.isActive
                  ? 'bg-emerald-500/10 text-emerald-400 ring-emerald-500/20'
                  : 'bg-slate-500/10 text-slate-400 ring-slate-500/20'"
              >
                {{ user.isActive ? 'Activo' : 'Inactivo' }}
              </span>
            </td>
            <td class="px-6 py-4 text-slate-500 text-xs">
              {{ user.lastLoginAt ? new Date(user.lastLoginAt).toLocaleDateString('es-MX') : 'Nunca' }}
            </td>
            <td class="px-6 py-4 text-right">
              <button @click="openEdit(user)" class="text-slate-400 hover:text-indigo-400 transition-colors" title="Editar">
                <svg class="w-4 h-4 inline" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                </svg>
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Modal crear / editar -->
    <ModalDialog :show="showModal" :title="isEditing ? 'Editar Usuario' : 'Nuevo Usuario'" @close="showModal = false">
      <form @submit.prevent="handleSave" class="space-y-4">
        <div v-if="!isEditing">
          <label class="block text-sm text-slate-400 mb-1">Usuario <span class="text-red-400">*</span></label>
          <input v-model="form.username" required maxlength="50"
            class="w-full px-3 py-2 bg-slate-700 border border-slate-600 rounded-lg text-slate-200 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
            placeholder="nombre.apellido" />
        </div>

        <div>
          <label class="block text-sm text-slate-400 mb-1">Nombre completo <span class="text-red-400">*</span></label>
          <input v-model="form.displayName" required maxlength="100"
            class="w-full px-3 py-2 bg-slate-700 border border-slate-600 rounded-lg text-slate-200 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
            placeholder="Nombre Apellido" />
        </div>

        <div>
          <label class="block text-sm text-slate-400 mb-1">Correo electrónico <span class="text-red-400">*</span></label>
          <input v-model="form.email" type="email" required maxlength="150"
            class="w-full px-3 py-2 bg-slate-700 border border-slate-600 rounded-lg text-slate-200 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
            placeholder="correo@empresa.com" />
        </div>

        <div v-if="!isEditing">
          <label class="block text-sm text-slate-400 mb-1">Contraseña <span class="text-red-400">*</span></label>
          <input v-model="form.password" type="password" required minlength="6"
            class="w-full px-3 py-2 bg-slate-700 border border-slate-600 rounded-lg text-slate-200 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
            placeholder="Mínimo 6 caracteres" />
        </div>

        <div v-if="isEditing">
          <label class="block text-sm text-slate-400 mb-1">Nueva contraseña <span class="text-slate-500">(opcional)</span></label>
          <input v-model="form.newPassword" type="password" minlength="6"
            class="w-full px-3 py-2 bg-slate-700 border border-slate-600 rounded-lg text-slate-200 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
            placeholder="Dejar vacío para no cambiar" />
        </div>

        <div>
          <label class="block text-sm text-slate-400 mb-1">Rol <span class="text-red-400">*</span></label>
          <select v-model="form.role"
            class="w-full px-3 py-2 bg-slate-700 border border-slate-600 rounded-lg text-slate-200 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500">
            <option v-for="r in ROLES" :key="r.value" :value="r.value">{{ r.label }}</option>
          </select>
        </div>

        <div>
          <label class="block text-sm text-slate-400 mb-1">Departamento</label>
          <select v-model="form.departmentId"
            class="w-full px-3 py-2 bg-slate-700 border border-slate-600 rounded-lg text-slate-200 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500">
            <option :value="null">Sin departamento</option>
            <option v-for="d in departments" :key="d.departmentId" :value="d.departmentId">
              {{ d.departmentName }}
            </option>
          </select>
        </div>

        <div v-if="isEditing" class="flex items-center gap-3">
          <label class="relative inline-flex items-center cursor-pointer">
            <input type="checkbox" v-model="form.isActive" class="sr-only peer">
            <div class="w-9 h-5 bg-slate-600 rounded-full peer peer-checked:bg-indigo-600 peer-checked:after:translate-x-full after:content-[''] after:absolute after:top-0.5 after:left-0.5 after:bg-white after:rounded-full after:h-4 after:w-4 after:transition-all"></div>
          </label>
          <span class="text-sm text-slate-300">{{ form.isActive ? 'Activo' : 'Inactivo' }}</span>
        </div>

        <div class="flex justify-end gap-3 pt-2">
          <button type="button" @click="showModal = false" class="px-4 py-2 text-sm text-slate-300 hover:text-white transition-colors">
            Cancelar
          </button>
          <button type="submit" :disabled="saving"
            class="px-4 py-2 bg-indigo-600 hover:bg-indigo-500 disabled:opacity-50 text-white rounded-lg text-sm font-medium transition-colors">
            {{ saving ? 'Guardando...' : isEditing ? 'Guardar cambios' : 'Crear usuario' }}
          </button>
        </div>
      </form>
    </ModalDialog>

    <!-- Toast -->
    <Transition name="fade">
      <div v-if="toast" class="fixed bottom-6 right-6 px-5 py-3 rounded-lg text-sm font-medium shadow-lg z-50"
        :class="toast.type === 'success' ? 'bg-emerald-600 text-white' : 'bg-red-600 text-white'">
        {{ toast.message }}
      </div>
    </Transition>
  </div>
</template>

<style scoped>
.fade-enter-active, .fade-leave-active { transition: opacity 0.3s; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
</style>
