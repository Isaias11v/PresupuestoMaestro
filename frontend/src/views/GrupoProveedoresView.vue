<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import ModalDialog from '../components/ModalDialog.vue'
import { grupoProveedorService, type GrupoProveedor, type GrupoProveedorPayload } from '../services/grupoProveedorService'

// ── State ───────────────────────────────────────────────
const grupos = ref<GrupoProveedor[]>([])
const loading = ref(true)
const searchQuery = ref('')
const showModal = ref(false)
const isEditing = ref(false)
const saving = ref(false)
const deleteConfirm = ref<string | null>(null)
const toast = ref<{ message: string; type: 'success' | 'error' } | null>(null)

const emptyForm = (): GrupoProveedorPayload => ({
  clave: '',
  nombre: '',
  empresaRfc: '',
  grupoPortal: null,
})

const form = ref<GrupoProveedorPayload>(emptyForm())
let editingClave: string | null = null

// ── Computed ────────────────────────────────────────────
const filteredGrupos = computed(() => {
  const q = searchQuery.value.toLowerCase().trim()
  if (!q) return grupos.value
  return grupos.value.filter(
    (g) =>
      g.clave.toLowerCase().includes(q) ||
      g.nombre.toLowerCase().includes(q) ||
      g.empresaRfc.toLowerCase().includes(q) ||
      (g.grupoPortal && g.grupoPortal.toLowerCase().includes(q))
  )
})

// ── Métodos ─────────────────────────────────────────────
async function loadGrupos() {
  loading.value = true
  try {
    grupos.value = await grupoProveedorService.getAll()
  } catch {
    showToast('Error al cargar los grupos de proveedores.', 'error')
  } finally {
    loading.value = false
  }
}

function openCreate() {
  isEditing.value = false
  editingClave = null
  form.value = emptyForm()
  showModal.value = true
}

function openEdit(grupo: GrupoProveedor) {
  isEditing.value = true
  editingClave = grupo.clave
  form.value = { ...grupo }
  showModal.value = true
}

async function handleSave() {
  saving.value = true
  try {
    if (isEditing.value && editingClave) {
      await grupoProveedorService.update(editingClave, form.value)
      const idx = grupos.value.findIndex((g) => g.clave === editingClave)
      if (idx !== -1) grupos.value[idx] = { ...form.value }
      showToast('Grupo actualizado correctamente.', 'success')
    } else {
      const created = await grupoProveedorService.create(form.value)
      grupos.value.push(created)
      showToast('Grupo creado correctamente.', 'success')
    }
    showModal.value = false
  } catch (err: any) {
    const msg = err?.response?.data?.mensaje ?? 'Error al guardar el grupo.'
    showToast(msg, 'error')
  } finally {
    saving.value = false
  }
}

async function confirmDelete(clave: string) {
  deleteConfirm.value = clave
}

async function handleDelete() {
  if (!deleteConfirm.value) return
  try {
    await grupoProveedorService.remove(deleteConfirm.value)
    grupos.value = grupos.value.filter((g) => g.clave !== deleteConfirm.value)
    showToast('Grupo eliminado.', 'success')
  } catch {
    showToast('Error al eliminar el grupo.', 'error')
  } finally {
    deleteConfirm.value = null
  }
}

function showToast(message: string, type: 'success' | 'error') {
  toast.value = { message, type }
  setTimeout(() => (toast.value = null), 3500)
}

onMounted(loadGrupos)
</script>

<template>
  <div class="p-6 space-y-6">
    <!-- Encabezado -->
    <div class="flex items-center justify-between">
      <div>
        <h1 class="text-2xl font-bold text-white">Grupos de Proveedores</h1>
        <p class="text-slate-400 text-sm mt-1">Catálogo de grupos para clasificación de proveedores</p>
      </div>
      <button
        @click="openCreate"
        class="flex items-center gap-2 px-4 py-2 bg-indigo-600 hover:bg-indigo-500 text-white rounded-lg text-sm font-medium transition-colors"
      >
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
        </svg>
        Nuevo Grupo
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
        placeholder="Buscar por clave, nombre, RFC o portal..."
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
            <th class="text-left px-6 py-3">Clave</th>
            <th class="text-left px-6 py-3">Nombre</th>
            <th class="text-left px-6 py-3">RFC Empresa</th>
            <th class="text-left px-6 py-3">Grupo Portal</th>
            <th class="text-right px-6 py-3">Acciones</th>
          </tr>
        </thead>
        <tbody class="divide-y divide-slate-700">
          <tr v-if="filteredGrupos.length === 0">
            <td colspan="5" class="text-center py-10 text-slate-500">
              {{ searchQuery ? 'Sin resultados para la búsqueda.' : 'No hay grupos registrados.' }}
            </td>
          </tr>
          <tr
            v-for="grupo in filteredGrupos"
            :key="grupo.clave"
            class="hover:bg-slate-750 transition-colors"
          >
            <td class="px-6 py-4">
              <span class="font-mono text-indigo-400 font-medium">{{ grupo.clave }}</span>
            </td>
            <td class="px-6 py-4 text-slate-200 font-medium">{{ grupo.nombre }}</td>
            <td class="px-6 py-4 text-slate-300">{{ grupo.empresaRfc }}</td>
            <td class="px-6 py-4 text-slate-400">{{ grupo.grupoPortal ?? '—' }}</td>
            <td class="px-6 py-4 text-right space-x-2">
              <button
                @click="openEdit(grupo)"
                class="text-slate-400 hover:text-indigo-400 transition-colors"
                title="Editar"
              >
                <svg class="w-4 h-4 inline" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                </svg>
              </button>
              <button
                @click="confirmDelete(grupo.clave)"
                class="text-slate-400 hover:text-red-400 transition-colors"
                title="Eliminar"
              >
                <svg class="w-4 h-4 inline" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                </svg>
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Modal crear / editar -->
    <ModalDialog :show="showModal" :title="isEditing ? 'Editar Grupo' : 'Nuevo Grupo'" @close="showModal = false">
      <form @submit.prevent="handleSave" class="space-y-4">
        <div>
          <label class="block text-sm text-slate-400 mb-1">Clave <span class="text-red-400">*</span></label>
          <input
            v-model="form.clave"
            :disabled="isEditing"
            required
            maxlength="20"
            class="w-full px-3 py-2 bg-slate-700 border border-slate-600 rounded-lg text-slate-200 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500 disabled:opacity-50 disabled:cursor-not-allowed"
            placeholder="ej. GRP-001"
          />
        </div>
        <div>
          <label class="block text-sm text-slate-400 mb-1">Nombre <span class="text-red-400">*</span></label>
          <input
            v-model="form.nombre"
            required
            maxlength="200"
            class="w-full px-3 py-2 bg-slate-700 border border-slate-600 rounded-lg text-slate-200 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
            placeholder="Nombre del grupo"
          />
        </div>
        <div>
          <label class="block text-sm text-slate-400 mb-1">RFC Empresa <span class="text-red-400">*</span></label>
          <input
            v-model="form.empresaRfc"
            required
            maxlength="20"
            class="w-full px-3 py-2 bg-slate-700 border border-slate-600 rounded-lg text-slate-200 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
            placeholder="RFC de la empresa"
          />
        </div>
        <div>
          <label class="block text-sm text-slate-400 mb-1">Grupo Portal</label>
          <input
            v-model="form.grupoPortal"
            maxlength="50"
            class="w-full px-3 py-2 bg-slate-700 border border-slate-600 rounded-lg text-slate-200 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500"
            placeholder="Opcional"
          />
        </div>
        <div class="flex justify-end gap-3 pt-2">
          <button
            type="button"
            @click="showModal = false"
            class="px-4 py-2 text-sm text-slate-300 hover:text-white transition-colors"
          >
            Cancelar
          </button>
          <button
            type="submit"
            :disabled="saving"
            class="px-4 py-2 bg-indigo-600 hover:bg-indigo-500 disabled:opacity-50 text-white rounded-lg text-sm font-medium transition-colors"
          >
            {{ saving ? 'Guardando...' : isEditing ? 'Guardar cambios' : 'Crear grupo' }}
          </button>
        </div>
      </form>
    </ModalDialog>

    <!-- Modal confirmación de eliminación -->
    <ModalDialog :show="deleteConfirm !== null" title="Confirmar eliminación" @close="deleteConfirm = null">
      <p class="text-slate-300 text-sm mb-6">
        ¿Seguro que deseas eliminar el grupo <span class="font-mono text-indigo-400">{{ deleteConfirm }}</span>?
        Esta acción no se puede deshacer.
      </p>
      <div class="flex justify-end gap-3">
        <button @click="deleteConfirm = null" class="px-4 py-2 text-sm text-slate-300 hover:text-white transition-colors">
          Cancelar
        </button>
        <button
          @click="handleDelete"
          class="px-4 py-2 bg-red-600 hover:bg-red-500 text-white rounded-lg text-sm font-medium transition-colors"
        >
          Eliminar
        </button>
      </div>
    </ModalDialog>

    <!-- Toast -->
    <Transition name="fade">
      <div
        v-if="toast"
        class="fixed bottom-6 right-6 px-5 py-3 rounded-lg text-sm font-medium shadow-lg z-50"
        :class="toast.type === 'success' ? 'bg-emerald-600 text-white' : 'bg-red-600 text-white'"
      >
        {{ toast.message }}
      </div>
    </Transition>
  </div>
</template>

<style scoped>
.fade-enter-active, .fade-leave-active { transition: opacity 0.3s; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
</style>
