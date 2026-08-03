<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import ModalDialog from '../components/ModalDialog.vue'
import { costCenterService, type CostCenter, type CostCenterPayload } from '../services/costCenterService'
import { departmentService, type Department } from '../services/departmentService'

const costCenters = ref<CostCenter[]>([])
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

const form = ref<CostCenterPayload>({
  costCenterCode: '', costCenterName: '', departmentId: 0,
  isActive: true, createdBy: 'Admin',
})
let editingId: number | null = null

const filtered = computed(() => {
  const q = searchQuery.value.toLowerCase().trim()
  if (!q) return costCenters.value
  return costCenters.value.filter(cc =>
    cc.costCenterCode.toLowerCase().includes(q) ||
    cc.costCenterName.toLowerCase().includes(q))
})

function getDeptName(id: number) {
  return departments.value.find(d => d.departmentId === id)?.departmentName || '—'
}

async function loadData() {
  loading.value = true
  try {
    const [cc, deps] = await Promise.all([costCenterService.getAll(), departmentService.getAll()])
    costCenters.value = cc; departments.value = deps
    offlineMode.value = false
  } catch {
    offlineMode.value = true
    if (departments.value.length === 0) {
      departments.value = [
        { departmentId: 1, departmentCode: 'DEPT-001', departmentName: 'Recursos Humanos', manager: null, isActive: true, createdBy: 'Admin', createdAt: '', lastModifiedBy: null, lastModifiedAt: null },
        { departmentId: 2, departmentCode: 'DEPT-002', departmentName: 'Finanzas', manager: null, isActive: true, createdBy: 'Admin', createdAt: '', lastModifiedBy: null, lastModifiedAt: null },
      ]
    }
    if (costCenters.value.length === 0) {
      costCenters.value = [
        { costCenterId: 1, costCenterCode: 'CC-RH-001', costCenterName: 'Nómina Administrativa', departmentId: 1, isActive: true, createdBy: 'Admin', createdAt: '2026-01-15T10:00:00Z' },
        { costCenterId: 2, costCenterCode: 'CC-FN-001', costCenterName: 'Contabilidad General', departmentId: 2, isActive: true, createdBy: 'Admin', createdAt: '2026-01-15T10:00:00Z' },
      ]
      nextLocalId = 3
    }
  } finally { loading.value = false }
}

function openCreate() {
  isEditing.value = false; editingId = null
  form.value = { costCenterCode: '', costCenterName: '', departmentId: departments.value[0]?.departmentId || 0, isActive: true, createdBy: 'Admin' }
  showModal.value = true
}

function openEdit(cc: CostCenter) {
  isEditing.value = true; editingId = cc.costCenterId
  form.value = { costCenterCode: cc.costCenterCode, costCenterName: cc.costCenterName, departmentId: cc.departmentId, isActive: cc.isActive, createdBy: cc.createdBy }
  showModal.value = true
}

async function handleSave() {
  if (!form.value.costCenterCode.trim() || !form.value.costCenterName.trim()) { showToast('Código y nombre obligatorios.', 'error'); return }
  saving.value = true
  try {
    if (offlineMode.value) {
      if (isEditing.value && editingId) {
        const cc = costCenters.value.find(c => c.costCenterId === editingId)
        if (cc) { Object.assign(cc, { costCenterCode: form.value.costCenterCode, costCenterName: form.value.costCenterName, departmentId: form.value.departmentId, isActive: form.value.isActive }) }
        showToast('Centro actualizado.', 'success')
      } else {
        costCenters.value.push({ costCenterId: nextLocalId++, costCenterCode: form.value.costCenterCode, costCenterName: form.value.costCenterName, departmentId: form.value.departmentId, isActive: form.value.isActive, createdBy: 'Admin', createdAt: new Date().toISOString() })
        showToast('Centro creado.', 'success')
      }
      showModal.value = false
    } else {
      if (isEditing.value && editingId) { await costCenterService.update(editingId, form.value); showToast('Centro actualizado.', 'success') }
      else { await costCenterService.create(form.value); showToast('Centro creado.', 'success') }
      showModal.value = false; await loadData()
    }
  } catch(e: any) { showToast(e?.response?.data?.mensaje || 'Error al guardar.', 'error') }
  finally { saving.value = false }
}

async function handleDelete(id: number) {
  try {
    if (offlineMode.value) {
      const cc = costCenters.value.find(c => c.costCenterId === id)
      if (cc) cc.isActive = false
    } else {
      await costCenterService.remove(id); await loadData()
    }
    showToast('Centro desactivado.', 'success'); deleteConfirm.value = null
  } catch { showToast('Error al eliminar.', 'error') }
}

function showToast(message: string, type: 'success' | 'error') {
  toast.value = { message, type }; setTimeout(() => { toast.value = null }, 4000)
}

onMounted(loadData)
</script>

<template>
  <div>
    <transition name="fade"><div v-if="toast" :class="['fixed right-6 top-20 z-50 flex items-center gap-3 rounded-xl border px-5 py-3 shadow-xl backdrop-blur-sm', toast.type === 'success' ? 'border-emerald-500/30 bg-emerald-950/90 text-emerald-300' : 'border-rose-500/30 bg-rose-950/90 text-rose-300']"><span class="text-sm font-medium">{{ toast.message }}</span></div></transition>

    <div class="mb-6 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
      <p class="text-sm text-slate-400">{{ costCenters.filter(c => c.isActive).length }} centros activos · {{ costCenters.length }} total</p>
      <button @click="openCreate" class="inline-flex items-center gap-2 rounded-xl bg-brand-600 px-4 py-2.5 text-sm font-semibold text-white shadow-lg shadow-brand-600/25 hover:bg-brand-500 active:scale-95">
        <svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5"><path stroke-linecap="round" stroke-linejoin="round" d="M12 4.5v15m7.5-7.5h-15" /></svg>
        Nuevo Centro de Costo
      </button>
    </div>

    <div class="relative mb-5">
      <svg class="absolute left-3.5 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-500" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M21 21l-5.197-5.197m0 0A7.5 7.5 0 105.196 5.196a7.5 7.5 0 0010.607 10.607z" /></svg>
      <input v-model="searchQuery" type="text" placeholder="Buscar centro de costo..." class="w-full rounded-xl border border-slate-800 bg-slate-900/50 py-2.5 pl-10 pr-4 text-sm text-white placeholder-slate-500 focus:border-brand-500/50 focus:outline-none focus:ring-2 focus:ring-brand-500/20" />
    </div>

    <div class="overflow-hidden rounded-2xl border border-slate-800/50 bg-slate-900/30 shadow-xl">
      <div v-if="loading" class="p-8"><div v-for="n in 3" :key="n" class="mb-4 flex gap-4"><div class="h-5 w-20 animate-pulse rounded bg-slate-800" /><div class="h-5 w-40 animate-pulse rounded bg-slate-800" /></div></div>
      <table v-else class="w-full text-left text-sm">
        <thead><tr class="border-b border-slate-800/60 bg-slate-800/20">
          <th class="px-5 py-3.5 font-semibold text-slate-300">Código</th>
          <th class="px-5 py-3.5 font-semibold text-slate-300">Centro de Costo</th>
          <th class="hidden px-5 py-3.5 font-semibold text-slate-300 md:table-cell">Departamento</th>
          <th class="px-5 py-3.5 font-semibold text-slate-300">Estado</th>
          <th class="px-5 py-3.5 text-right font-semibold text-slate-300">Acciones</th>
        </tr></thead>
        <tbody class="divide-y divide-slate-800/40">
          <tr v-for="cc in filtered" :key="cc.costCenterId" class="group hover:bg-slate-800/20">
            <td class="px-5 py-3.5"><span class="rounded-lg bg-emerald-600/10 px-2.5 py-1 text-xs font-semibold text-emerald-400">{{ cc.costCenterCode }}</span></td>
            <td class="px-5 py-3.5 font-medium text-white">{{ cc.costCenterName }}</td>
            <td class="hidden px-5 py-3.5 text-slate-400 md:table-cell">{{ getDeptName(cc.departmentId) }}</td>
            <td class="px-5 py-3.5"><span :class="['inline-flex items-center gap-1 rounded-full px-2.5 py-0.5 text-xs font-medium', cc.isActive ? 'bg-emerald-500/10 text-emerald-400 ring-1 ring-emerald-500/20' : 'bg-slate-500/10 text-slate-400 ring-1 ring-slate-500/20']"><span class="h-1.5 w-1.5 rounded-full" :class="cc.isActive ? 'bg-emerald-400' : 'bg-slate-500'" />{{ cc.isActive ? 'Activo' : 'Inactivo' }}</span></td>
            <td class="px-5 py-3.5"><div class="flex items-center justify-end gap-1.5">
              <button @click="openEdit(cc)" class="rounded-lg p-1.5 text-slate-500 opacity-0 hover:bg-brand-600/10 hover:text-brand-400 group-hover:opacity-100"><svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M16.862 4.487l1.687-1.688a1.875 1.875 0 112.652 2.652L10.582 16.07a4.5 4.5 0 01-1.897 1.13L6 18l.8-2.685a4.5 4.5 0 011.13-1.897l8.932-8.931zm0 0L19.5 7.125" /></svg></button>
              <button v-if="deleteConfirm !== cc.costCenterId" @click="deleteConfirm = cc.costCenterId" class="rounded-lg p-1.5 text-slate-500 opacity-0 hover:bg-rose-600/10 hover:text-rose-400 group-hover:opacity-100"><svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M14.74 9l-.346 9m-4.788 0L9.26 9m9.968-3.21c.342.052.682.107 1.022.166m-1.022-.165L18.16 19.673a2.25 2.25 0 01-2.244 2.077H8.084a2.25 2.25 0 01-2.244-2.077L4.772 5.79m14.456 0a48.108 48.108 0 00-3.478-.397m-12 .562c.34-.059.68-.114 1.022-.165m0 0a48.11 48.11 0 013.478-.397m7.5 0v-.916c0-1.18-.91-2.164-2.09-2.201a51.964 51.964 0 00-3.32 0c-1.18.037-2.09 1.022-2.09 2.201v.916m7.5 0a48.667 48.667 0 00-7.5 0" /></svg></button>
              <div v-else class="flex items-center gap-1"><button @click="handleDelete(cc.costCenterId)" class="rounded-lg bg-rose-600/20 px-2 py-1 text-xs text-rose-400 hover:bg-rose-600/30">Confirmar</button><button @click="deleteConfirm = null" class="rounded-lg px-2 py-1 text-xs text-slate-400 hover:text-white">Cancelar</button></div>
            </div></td>
          </tr>
          <tr v-if="filtered.length === 0"><td colspan="5" class="px-5 py-16 text-center text-sm text-slate-500">{{ searchQuery ? 'Sin resultados' : 'No hay centros de costo' }}</td></tr>
        </tbody>
      </table>
      <div v-if="filtered.length > 0" class="flex items-center justify-between border-t border-slate-800/40 px-5 py-3 text-xs text-slate-500"><span>{{ filtered.length }} de {{ costCenters.length }}</span><span>admindb</span></div>
    </div>

    <ModalDialog :show="showModal" :title="isEditing ? 'Editar Centro' : 'Nuevo Centro de Costo'" @close="showModal = false">
      <form @submit.prevent="handleSave" class="space-y-5">
        <div><label class="mb-1.5 block text-sm font-medium text-slate-300">Código *</label><input v-model="form.costCenterCode" type="text" placeholder="CC-RH-001" class="w-full rounded-xl border border-slate-700 bg-slate-800/50 px-4 py-2.5 text-sm text-white placeholder-slate-500 focus:border-brand-500 focus:outline-none focus:ring-2 focus:ring-brand-500/20" required /></div>
        <div><label class="mb-1.5 block text-sm font-medium text-slate-300">Nombre *</label><input v-model="form.costCenterName" type="text" placeholder="Nómina Administrativa" class="w-full rounded-xl border border-slate-700 bg-slate-800/50 px-4 py-2.5 text-sm text-white placeholder-slate-500 focus:border-brand-500 focus:outline-none focus:ring-2 focus:ring-brand-500/20" required /></div>
        <div><label class="mb-1.5 block text-sm font-medium text-slate-300">Departamento *</label>
          <select v-model.number="form.departmentId" class="w-full rounded-xl border border-slate-700 bg-slate-800/50 px-4 py-2.5 text-sm text-white focus:border-brand-500 focus:outline-none focus:ring-2 focus:ring-brand-500/20">
            <option v-for="d in departments" :key="d.departmentId" :value="d.departmentId">{{ d.departmentCode }} — {{ d.departmentName }}</option>
          </select>
        </div>
      </form>
      <template #footer>
        <button @click="showModal = false" class="rounded-xl border border-slate-700 px-4 py-2 text-sm text-slate-300 hover:bg-slate-800">Cancelar</button>
        <button @click="handleSave" :disabled="saving" class="rounded-xl bg-brand-600 px-5 py-2 text-sm font-semibold text-white shadow-lg hover:bg-brand-500 disabled:opacity-50">{{ isEditing ? 'Guardar' : 'Crear' }}</button>
      </template>
    </ModalDialog>
  </div>
</template>
