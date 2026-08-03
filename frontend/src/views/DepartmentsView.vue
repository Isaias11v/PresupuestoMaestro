<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import ModalDialog from '../components/ModalDialog.vue'
import { departmentService, type Department, type DepartmentPayload } from '../services/departmentService'

// ── State ───────────────────────────────────────────────
const departments = ref<Department[]>([])
const loading = ref(true)
const searchQuery = ref('')
const showModal = ref(false)
const isEditing = ref(false)
const saving = ref(false)
const deleteConfirm = ref<number | null>(null)
const toast = ref<{ message: string; type: 'success' | 'error' } | null>(null)
const offlineMode = ref(false)
let nextLocalId = 100

const form = ref<DepartmentPayload>({
  departmentCode: '',
  departmentName: '',
  manager: null,
  isActive: true,
  createdBy: 'Admin',
  lastModifiedBy: null,
  lastModifiedAt: null,
})

let editingId: number | null = null

// ── Computed ────────────────────────────────────────────
const filteredDepartments = computed(() => {
  const q = searchQuery.value.toLowerCase().trim()
  if (!q) return departments.value
  return departments.value.filter(
    (d) =>
      d.departmentCode.toLowerCase().includes(q) ||
      d.departmentName.toLowerCase().includes(q) ||
      (d.manager && d.manager.toLowerCase().includes(q))
  )
})

const activeDepartments = computed(() =>
  departments.value.filter((d) => d.isActive).length
)

// ── Methods ─────────────────────────────────────────────
async function loadDepartments() {
  loading.value = true
  try {
    departments.value = await departmentService.getAll()
    offlineMode.value = false
  } catch {
    offlineMode.value = true
    // Datos de demostración cuando el backend no está disponible
    if (departments.value.length === 0) {
      departments.value = [
        { departmentId: 1, departmentCode: 'DEPT-001', departmentName: 'Recursos Humanos', manager: 'María García', isActive: true, createdBy: 'Admin', createdAt: '2026-01-15T10:00:00Z', lastModifiedBy: null, lastModifiedAt: null },
        { departmentId: 2, departmentCode: 'DEPT-002', departmentName: 'Finanzas', manager: 'Carlos López', isActive: true, createdBy: 'Admin', createdAt: '2026-01-15T10:00:00Z', lastModifiedBy: null, lastModifiedAt: null },
        { departmentId: 3, departmentCode: 'DEPT-003', departmentName: 'Tecnología', manager: 'Ana Martínez', isActive: true, createdBy: 'Admin', createdAt: '2026-01-15T10:00:00Z', lastModifiedBy: null, lastModifiedAt: null },
        { departmentId: 4, departmentCode: 'DEPT-004', departmentName: 'Operaciones', manager: 'Pedro Sánchez', isActive: true, createdBy: 'Admin', createdAt: '2026-01-15T10:00:00Z', lastModifiedBy: null, lastModifiedAt: null },
        { departmentId: 5, departmentCode: 'DEPT-005', departmentName: 'Ventas', manager: 'Laura Rodríguez', isActive: false, createdBy: 'Admin', createdAt: '2026-01-15T10:00:00Z', lastModifiedBy: null, lastModifiedAt: null },
      ]
      nextLocalId = 6
    }
  } finally {
    loading.value = false
  }
}

function openCreate() {
  isEditing.value = false
  editingId = null
  form.value = {
    departmentCode: '',
    departmentName: '',
    manager: null,
    isActive: true,
    createdBy: 'Admin',
    lastModifiedBy: null,
    lastModifiedAt: null,
  }
  showModal.value = true
}

function openEdit(dept: Department) {
  isEditing.value = true
  editingId = dept.departmentId
  form.value = {
    departmentCode: dept.departmentCode,
    departmentName: dept.departmentName,
    manager: dept.manager,
    isActive: dept.isActive,
    createdBy: dept.createdBy,
    lastModifiedBy: 'Admin',
    lastModifiedAt: null,
  }
  showModal.value = true
}

async function handleSave() {
  if (!form.value.departmentCode.trim() || !form.value.departmentName.trim()) {
    showToast('El código y nombre son obligatorios.', 'error')
    return
  }

  saving.value = true
  try {
    if (offlineMode.value) {
      // Operación local sin backend
      if (isEditing.value && editingId) {
        const dept = departments.value.find(d => d.departmentId === editingId)
        if (dept) {
          dept.departmentCode = form.value.departmentCode
          dept.departmentName = form.value.departmentName
          dept.manager = form.value.manager
          dept.isActive = form.value.isActive
          dept.lastModifiedBy = 'Admin'
          dept.lastModifiedAt = new Date().toISOString()
        }
        showToast('Departamento actualizado correctamente.', 'success')
      } else {
        departments.value.push({
          departmentId: nextLocalId++,
          departmentCode: form.value.departmentCode,
          departmentName: form.value.departmentName,
          manager: form.value.manager,
          isActive: form.value.isActive,
          createdBy: 'Admin',
          createdAt: new Date().toISOString(),
          lastModifiedBy: null,
          lastModifiedAt: null,
        })
        showToast('Departamento creado correctamente.', 'success')
      }
      showModal.value = false
    } else {
      if (isEditing.value && editingId) {
        await departmentService.update(editingId, form.value)
        showToast('Departamento actualizado correctamente.', 'success')
      } else {
        await departmentService.create(form.value)
        showToast('Departamento creado correctamente.', 'success')
      }
      showModal.value = false
      await loadDepartments()
    }
  } catch (error: any) {
    const msg = error?.response?.data?.mensaje || 'Error al guardar el departamento.'
    showToast(msg, 'error')
  } finally {
    saving.value = false
  }
}

async function handleDelete(id: number) {
  try {
    if (offlineMode.value) {
      const dept = departments.value.find(d => d.departmentId === id)
      if (dept) dept.isActive = false
    } else {
      await departmentService.remove(id)
      await loadDepartments()
    }
    showToast('Departamento desactivado correctamente.', 'success')
    deleteConfirm.value = null
  } catch {
    showToast('Error al eliminar el departamento.', 'error')
  }
}

function showToast(message: string, type: 'success' | 'error') {
  toast.value = { message, type }
  setTimeout(() => {
    toast.value = null
  }, 4000)
}

function formatDate(dateStr: string): string {
  return new Date(dateStr).toLocaleDateString('es-MX', {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
  })
}

onMounted(loadDepartments)
</script>

<template>
  <div>
    <!-- Toast Notification -->
    <transition name="fade">
      <div
        v-if="toast"
        :class="[
          'fixed right-6 top-20 z-50 flex items-center gap-3 rounded-xl border px-5 py-3 shadow-xl backdrop-blur-sm',
          toast.type === 'success'
            ? 'border-emerald-500/30 bg-emerald-950/90 text-emerald-300'
            : 'border-rose-500/30 bg-rose-950/90 text-rose-300',
        ]"
      >
        <svg class="h-5 w-5 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
          <path
            v-if="toast.type === 'success'"
            stroke-linecap="round"
            stroke-linejoin="round"
            d="M9 12.75L11.25 15 15 9.75M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
          />
          <path
            v-else
            stroke-linecap="round"
            stroke-linejoin="round"
            d="M12 9v3.75m9-.75a9 9 0 11-18 0 9 9 0 0118 0zm-9 3.75h.008v.008H12v-.008z"
          />
        </svg>
        <span class="text-sm font-medium">{{ toast.message }}</span>
      </div>
    </transition>

    <!-- Page Header -->
    <div class="mb-6 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
      <div>
        <p class="text-sm text-slate-400">
          {{ activeDepartments }} departamento{{ activeDepartments !== 1 ? 's' : '' }} activo{{ activeDepartments !== 1 ? 's' : '' }}
          · {{ departments.length }} total
        </p>
      </div>
      <button
        @click="openCreate"
        class="inline-flex items-center gap-2 rounded-xl bg-brand-600 px-4 py-2.5 text-sm font-semibold text-white shadow-lg shadow-brand-600/25 transition-all hover:bg-brand-500 hover:shadow-brand-500/30 active:scale-95"
      >
        <svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5">
          <path stroke-linecap="round" stroke-linejoin="round" d="M12 4.5v15m7.5-7.5h-15" />
        </svg>
        Nuevo Departamento
      </button>
    </div>

    <!-- Search Bar -->
    <div class="mb-5">
      <div class="relative">
        <svg
          class="absolute left-3.5 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-500"
          fill="none"
          viewBox="0 0 24 24"
          stroke="currentColor"
          stroke-width="2"
        >
          <path stroke-linecap="round" stroke-linejoin="round" d="M21 21l-5.197-5.197m0 0A7.5 7.5 0 105.196 5.196a7.5 7.5 0 0010.607 10.607z" />
        </svg>
        <input
          v-model="searchQuery"
          type="text"
          placeholder="Buscar por código, nombre o responsable..."
          class="w-full rounded-xl border border-slate-800 bg-slate-900/50 py-2.5 pl-10 pr-4 text-sm text-white placeholder-slate-500 transition-colors focus:border-brand-500/50 focus:outline-none focus:ring-2 focus:ring-brand-500/20"
        />
      </div>
    </div>

    <!-- Table -->
    <div class="overflow-hidden rounded-2xl border border-slate-800/50 bg-slate-900/30 shadow-xl shadow-black/10">
      <!-- Loading -->
      <div v-if="loading" class="p-8">
        <div v-for="n in 5" :key="n" class="mb-4 flex gap-4">
          <div class="h-5 w-20 animate-pulse rounded bg-slate-800" />
          <div class="h-5 w-40 animate-pulse rounded bg-slate-800" />
          <div class="h-5 w-32 animate-pulse rounded bg-slate-800" />
          <div class="h-5 w-16 animate-pulse rounded bg-slate-800" />
        </div>
      </div>

      <!-- Data Table -->
      <table v-else class="w-full text-left text-sm">
        <thead>
          <tr class="border-b border-slate-800/60 bg-slate-800/20">
            <th class="px-5 py-3.5 font-semibold text-slate-300">Código</th>
            <th class="px-5 py-3.5 font-semibold text-slate-300">Departamento</th>
            <th class="hidden px-5 py-3.5 font-semibold text-slate-300 md:table-cell">Responsable</th>
            <th class="hidden px-5 py-3.5 font-semibold text-slate-300 lg:table-cell">Creado</th>
            <th class="px-5 py-3.5 font-semibold text-slate-300">Estado</th>
            <th class="px-5 py-3.5 text-right font-semibold text-slate-300">Acciones</th>
          </tr>
        </thead>
        <tbody class="divide-y divide-slate-800/40">
          <tr
            v-for="dept in filteredDepartments"
            :key="dept.departmentId"
            class="group transition-colors hover:bg-slate-800/20"
          >
            <td class="px-5 py-3.5">
              <span class="rounded-lg bg-brand-600/10 px-2.5 py-1 text-xs font-semibold text-brand-400">
                {{ dept.departmentCode }}
              </span>
            </td>
            <td class="px-5 py-3.5 font-medium text-white">
              {{ dept.departmentName }}
            </td>
            <td class="hidden px-5 py-3.5 text-slate-400 md:table-cell">
              {{ dept.manager || '—' }}
            </td>
            <td class="hidden px-5 py-3.5 text-slate-500 lg:table-cell">
              {{ formatDate(dept.createdAt) }}
            </td>
            <td class="px-5 py-3.5">
              <span
                :class="[
                  'inline-flex items-center gap-1 rounded-full px-2.5 py-0.5 text-xs font-medium',
                  dept.isActive
                    ? 'bg-emerald-500/10 text-emerald-400 ring-1 ring-emerald-500/20'
                    : 'bg-slate-500/10 text-slate-400 ring-1 ring-slate-500/20',
                ]"
              >
                <span
                  class="h-1.5 w-1.5 rounded-full"
                  :class="dept.isActive ? 'bg-emerald-400' : 'bg-slate-500'"
                />
                {{ dept.isActive ? 'Activo' : 'Inactivo' }}
              </span>
            </td>
            <td class="px-5 py-3.5">
              <div class="flex items-center justify-end gap-1.5">
                <button
                  @click="openEdit(dept)"
                  class="rounded-lg p-1.5 text-slate-500 opacity-0 transition-all hover:bg-brand-600/10 hover:text-brand-400 group-hover:opacity-100"
                  title="Editar"
                >
                  <svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                    <path stroke-linecap="round" stroke-linejoin="round" d="M16.862 4.487l1.687-1.688a1.875 1.875 0 112.652 2.652L10.582 16.07a4.5 4.5 0 01-1.897 1.13L6 18l.8-2.685a4.5 4.5 0 011.13-1.897l8.932-8.931zm0 0L19.5 7.125" />
                  </svg>
                </button>
                <button
                  v-if="deleteConfirm !== dept.departmentId"
                  @click="deleteConfirm = dept.departmentId"
                  class="rounded-lg p-1.5 text-slate-500 opacity-0 transition-all hover:bg-rose-600/10 hover:text-rose-400 group-hover:opacity-100"
                  title="Eliminar"
                >
                  <svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                    <path stroke-linecap="round" stroke-linejoin="round" d="M14.74 9l-.346 9m-4.788 0L9.26 9m9.968-3.21c.342.052.682.107 1.022.166m-1.022-.165L18.16 19.673a2.25 2.25 0 01-2.244 2.077H8.084a2.25 2.25 0 01-2.244-2.077L4.772 5.79m14.456 0a48.108 48.108 0 00-3.478-.397m-12 .562c.34-.059.68-.114 1.022-.165m0 0a48.11 48.11 0 013.478-.397m7.5 0v-.916c0-1.18-.91-2.164-2.09-2.201a51.964 51.964 0 00-3.32 0c-1.18.037-2.09 1.022-2.09 2.201v.916m7.5 0a48.667 48.667 0 00-7.5 0" />
                  </svg>
                </button>
                <div v-else class="flex items-center gap-1">
                  <button
                    @click="handleDelete(dept.departmentId)"
                    class="rounded-lg bg-rose-600/20 px-2 py-1 text-xs font-medium text-rose-400 transition-colors hover:bg-rose-600/30"
                  >
                    Confirmar
                  </button>
                  <button
                    @click="deleteConfirm = null"
                    class="rounded-lg px-2 py-1 text-xs font-medium text-slate-400 transition-colors hover:text-white"
                  >
                    Cancelar
                  </button>
                </div>
              </div>
            </td>
          </tr>

          <!-- Empty state -->
          <tr v-if="filteredDepartments.length === 0">
            <td colspan="6" class="px-5 py-16 text-center">
              <svg class="mx-auto h-12 w-12 text-slate-700" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1">
                <path stroke-linecap="round" stroke-linejoin="round" d="M20.25 7.5l-.625 10.632a2.25 2.25 0 01-2.247 2.118H6.622a2.25 2.25 0 01-2.247-2.118L3.75 7.5m6 4.125l2.25 2.25m0 0l2.25 2.25M12 13.875l2.25-2.25M12 13.875l-2.25 2.25M3.375 7.5h17.25c.621 0 1.125-.504 1.125-1.125v-1.5c0-.621-.504-1.125-1.125-1.125H3.375c-.621 0-1.125.504-1.125 1.125v1.5c0 .621.504 1.125 1.125 1.125z" />
              </svg>
              <p class="mt-3 text-sm font-medium text-slate-400">
                {{ searchQuery ? 'No se encontraron resultados' : 'No hay departamentos registrados' }}
              </p>
              <p class="mt-1 text-xs text-slate-600">
                {{ searchQuery ? 'Intenta con otro término de búsqueda' : 'Haz clic en "Nuevo Departamento" para comenzar' }}
              </p>
            </td>
          </tr>
        </tbody>
      </table>

      <!-- Table Footer -->
      <div
        v-if="filteredDepartments.length > 0"
        class="flex items-center justify-between border-t border-slate-800/40 px-5 py-3 text-xs text-slate-500"
      >
        <span>Mostrando {{ filteredDepartments.length }} de {{ departments.length }} registros</span>
        <span>Esquema: admindb</span>
      </div>
    </div>

    <!-- ── Create / Edit Modal ──────────────────────────── -->
    <ModalDialog
      :show="showModal"
      :title="isEditing ? 'Editar Departamento' : 'Nuevo Departamento'"
      @close="showModal = false"
    >
      <form @submit.prevent="handleSave" class="space-y-5">
        <div>
          <label class="mb-1.5 block text-sm font-medium text-slate-300">
            Código del Departamento <span class="text-rose-400">*</span>
          </label>
          <input
            v-model="form.departmentCode"
            type="text"
            placeholder="Ej: DEPT-001"
            class="w-full rounded-xl border border-slate-700 bg-slate-800/50 px-4 py-2.5 text-sm text-white placeholder-slate-500 transition-colors focus:border-brand-500 focus:outline-none focus:ring-2 focus:ring-brand-500/20"
            required
          />
        </div>

        <div>
          <label class="mb-1.5 block text-sm font-medium text-slate-300">
            Nombre del Departamento <span class="text-rose-400">*</span>
          </label>
          <input
            v-model="form.departmentName"
            type="text"
            placeholder="Ej: Recursos Humanos"
            class="w-full rounded-xl border border-slate-700 bg-slate-800/50 px-4 py-2.5 text-sm text-white placeholder-slate-500 transition-colors focus:border-brand-500 focus:outline-none focus:ring-2 focus:ring-brand-500/20"
            required
          />
        </div>

        <div>
          <label class="mb-1.5 block text-sm font-medium text-slate-300">
            Responsable
          </label>
          <input
            v-model="form.manager"
            type="text"
            placeholder="Nombre del responsable"
            class="w-full rounded-xl border border-slate-700 bg-slate-800/50 px-4 py-2.5 text-sm text-white placeholder-slate-500 transition-colors focus:border-brand-500 focus:outline-none focus:ring-2 focus:ring-brand-500/20"
          />
        </div>
      </form>

      <template #footer>
        <button
          @click="showModal = false"
          class="rounded-xl border border-slate-700 px-4 py-2 text-sm font-medium text-slate-300 transition-colors hover:bg-slate-800"
        >
          Cancelar
        </button>
        <button
          @click="handleSave"
          :disabled="saving"
          class="inline-flex items-center gap-2 rounded-xl bg-brand-600 px-5 py-2 text-sm font-semibold text-white shadow-lg shadow-brand-600/25 transition-all hover:bg-brand-500 disabled:cursor-not-allowed disabled:opacity-50"
        >
          <svg
            v-if="saving"
            class="h-4 w-4 animate-spin"
            fill="none"
            viewBox="0 0 24 24"
          >
            <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
            <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
          </svg>
          {{ isEditing ? 'Guardar Cambios' : 'Crear Departamento' }}
        </button>
      </template>
    </ModalDialog>
  </div>
</template>
