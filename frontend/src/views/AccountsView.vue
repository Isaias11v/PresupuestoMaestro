<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import ModalDialog from '../components/ModalDialog.vue'
import { accountService, type Account, type AccountPayload } from '../services/accountService'

const accounts = ref<Account[]>([])
const loading = ref(true)
const searchQuery = ref('')
const showModal = ref(false)
const isEditing = ref(false)
const saving = ref(false)
const deleteConfirm = ref<number | null>(null)
const toast = ref<{ message: string; type: 'success' | 'error' } | null>(null)
const offlineMode = ref(false)
let nextLocalId = 100

const form = ref<AccountPayload>({
  accountCode: '', accountName: '', description: null,
  nature: 'Deudora', level: 1, parentAccountId: null,
  isActive: true, createdBy: 'Admin',
})
let editingId: number | null = null

const filteredAccounts = computed(() => {
  const q = searchQuery.value.toLowerCase().trim()
  if (!q) return accounts.value
  return accounts.value.filter(a =>
    a.accountCode.toLowerCase().includes(q) ||
    a.accountName.toLowerCase().includes(q))
})

async function loadAccounts() {
  loading.value = true
  try { accounts.value = await accountService.getAll(); offlineMode.value = false }
  catch {
    offlineMode.value = true
    if (accounts.value.length === 0) {
      accounts.value = [
        { accountId: 1, accountCode: '5101-001', accountName: 'Sueldos y Salarios', description: 'Gasto por nómina', nature: 'Deudora', level: 3, parentAccountId: null, isActive: true, createdBy: 'Admin', createdAt: '2026-01-15T10:00:00Z' },
        { accountId: 2, accountCode: '5102-001', accountName: 'Renta de Oficina', description: null, nature: 'Deudora', level: 3, parentAccountId: null, isActive: true, createdBy: 'Admin', createdAt: '2026-02-01T10:00:00Z' },
      ]
      nextLocalId = 3
    }
  } finally { loading.value = false }
}

function openCreate() {
  isEditing.value = false; editingId = null
  form.value = { accountCode: '', accountName: '', description: null, nature: 'Deudora', level: 1, parentAccountId: null, isActive: true, createdBy: 'Admin' }
  showModal.value = true
}

function openEdit(a: Account) {
  isEditing.value = true; editingId = a.accountId
  form.value = { accountCode: a.accountCode, accountName: a.accountName, description: a.description, nature: a.nature, level: a.level, parentAccountId: a.parentAccountId, isActive: a.isActive, createdBy: a.createdBy }
  showModal.value = true
}

async function handleSave() {
  if (!form.value.accountCode.trim() || !form.value.accountName.trim()) { showToast('Código y nombre obligatorios.', 'error'); return }
  saving.value = true
  try {
    if (offlineMode.value) {
      if (isEditing.value && editingId) {
        const acc = accounts.value.find(a => a.accountId === editingId)
        if (acc) { Object.assign(acc, { accountCode: form.value.accountCode, accountName: form.value.accountName, description: form.value.description, nature: form.value.nature, level: form.value.level, parentAccountId: form.value.parentAccountId, isActive: form.value.isActive }) }
        showToast('Cuenta actualizada.', 'success')
      } else {
        accounts.value.push({ accountId: nextLocalId++, accountCode: form.value.accountCode, accountName: form.value.accountName, description: form.value.description, nature: form.value.nature, level: form.value.level, parentAccountId: form.value.parentAccountId, isActive: form.value.isActive, createdBy: 'Admin', createdAt: new Date().toISOString() })
        showToast('Cuenta creada.', 'success')
      }
      showModal.value = false
    } else {
      if (isEditing.value && editingId) { await accountService.update(editingId, form.value); showToast('Cuenta actualizada.', 'success') }
      else { await accountService.create(form.value); showToast('Cuenta creada.', 'success') }
      showModal.value = false; await loadAccounts()
    }
  } catch(e: any) { showToast(e?.response?.data?.mensaje || 'Error al guardar.', 'error') }
  finally { saving.value = false }
}

async function handleDelete(id: number) {
  try {
    if (offlineMode.value) {
      const acc = accounts.value.find(a => a.accountId === id)
      if (acc) acc.isActive = false
    } else {
      await accountService.remove(id); await loadAccounts()
    }
    showToast('Cuenta desactivada.', 'success'); deleteConfirm.value = null
  } catch { showToast('Error al eliminar.', 'error') }
}

function showToast(message: string, type: 'success' | 'error') {
  toast.value = { message, type }; setTimeout(() => { toast.value = null }, 4000)
}

onMounted(loadAccounts)
</script>

<template>
  <div>
    <transition name="fade"><div v-if="toast" :class="['fixed right-6 top-20 z-50 flex items-center gap-3 rounded-xl border px-5 py-3 shadow-xl backdrop-blur-sm', toast.type === 'success' ? 'border-emerald-500/30 bg-emerald-950/90 text-emerald-300' : 'border-rose-500/30 bg-rose-950/90 text-rose-300']"><span class="text-sm font-medium">{{ toast.message }}</span></div></transition>

    <div class="mb-6 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
      <p class="text-sm text-slate-400">{{ accounts.filter(a => a.isActive).length }} cuentas activas · {{ accounts.length }} total</p>
      <button @click="openCreate" class="inline-flex items-center gap-2 rounded-xl bg-brand-600 px-4 py-2.5 text-sm font-semibold text-white shadow-lg shadow-brand-600/25 hover:bg-brand-500 active:scale-95">
        <svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5"><path stroke-linecap="round" stroke-linejoin="round" d="M12 4.5v15m7.5-7.5h-15" /></svg>
        Nueva Cuenta
      </button>
    </div>

    <div class="relative mb-5">
      <svg class="absolute left-3.5 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-500" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M21 21l-5.197-5.197m0 0A7.5 7.5 0 105.196 5.196a7.5 7.5 0 0010.607 10.607z" /></svg>
      <input v-model="searchQuery" type="text" placeholder="Buscar por código o nombre..." class="w-full rounded-xl border border-slate-800 bg-slate-900/50 py-2.5 pl-10 pr-4 text-sm text-white placeholder-slate-500 focus:border-brand-500/50 focus:outline-none focus:ring-2 focus:ring-brand-500/20" />
    </div>

    <div class="overflow-hidden rounded-2xl border border-slate-800/50 bg-slate-900/30 shadow-xl">
      <div v-if="loading" class="p-8"><div v-for="n in 4" :key="n" class="mb-4 flex gap-4"><div class="h-5 w-20 animate-pulse rounded bg-slate-800" /><div class="h-5 w-40 animate-pulse rounded bg-slate-800" /></div></div>
      <table v-else class="w-full text-left text-sm">
        <thead><tr class="border-b border-slate-800/60 bg-slate-800/20">
          <th class="px-5 py-3.5 font-semibold text-slate-300">Código</th>
          <th class="px-5 py-3.5 font-semibold text-slate-300">Cuenta</th>
          <th class="hidden px-5 py-3.5 font-semibold text-slate-300 md:table-cell">Naturaleza</th>
          <th class="hidden px-5 py-3.5 font-semibold text-slate-300 lg:table-cell">Nivel</th>
          <th class="px-5 py-3.5 font-semibold text-slate-300">Estado</th>
          <th class="px-5 py-3.5 text-right font-semibold text-slate-300">Acciones</th>
        </tr></thead>
        <tbody class="divide-y divide-slate-800/40">
          <tr v-for="acc in filteredAccounts" :key="acc.accountId" class="group hover:bg-slate-800/20">
            <td class="px-5 py-3.5"><span class="rounded-lg bg-sky-600/10 px-2.5 py-1 text-xs font-semibold text-sky-400">{{ acc.accountCode }}</span></td>
            <td class="px-5 py-3.5"><p class="font-medium text-white">{{ acc.accountName }}</p><p v-if="acc.description" class="mt-0.5 text-xs text-slate-500">{{ acc.description }}</p></td>
            <td class="hidden px-5 py-3.5 text-slate-400 md:table-cell">{{ acc.nature }}</td>
            <td class="hidden px-5 py-3.5 lg:table-cell"><span class="rounded-full bg-slate-800 px-2 py-0.5 text-xs text-slate-300">Nivel {{ acc.level }}</span></td>
            <td class="px-5 py-3.5"><span :class="['inline-flex items-center gap-1 rounded-full px-2.5 py-0.5 text-xs font-medium', acc.isActive ? 'bg-emerald-500/10 text-emerald-400 ring-1 ring-emerald-500/20' : 'bg-slate-500/10 text-slate-400 ring-1 ring-slate-500/20']"><span class="h-1.5 w-1.5 rounded-full" :class="acc.isActive ? 'bg-emerald-400' : 'bg-slate-500'" />{{ acc.isActive ? 'Activa' : 'Inactiva' }}</span></td>
            <td class="px-5 py-3.5"><div class="flex items-center justify-end gap-1.5">
              <button @click="openEdit(acc)" class="rounded-lg p-1.5 text-slate-500 opacity-0 hover:bg-brand-600/10 hover:text-brand-400 group-hover:opacity-100"><svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M16.862 4.487l1.687-1.688a1.875 1.875 0 112.652 2.652L10.582 16.07a4.5 4.5 0 01-1.897 1.13L6 18l.8-2.685a4.5 4.5 0 011.13-1.897l8.932-8.931zm0 0L19.5 7.125" /></svg></button>
              <button v-if="deleteConfirm !== acc.accountId" @click="deleteConfirm = acc.accountId" class="rounded-lg p-1.5 text-slate-500 opacity-0 hover:bg-rose-600/10 hover:text-rose-400 group-hover:opacity-100"><svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M14.74 9l-.346 9m-4.788 0L9.26 9m9.968-3.21c.342.052.682.107 1.022.166m-1.022-.165L18.16 19.673a2.25 2.25 0 01-2.244 2.077H8.084a2.25 2.25 0 01-2.244-2.077L4.772 5.79m14.456 0a48.108 48.108 0 00-3.478-.397m-12 .562c.34-.059.68-.114 1.022-.165m0 0a48.11 48.11 0 013.478-.397m7.5 0v-.916c0-1.18-.91-2.164-2.09-2.201a51.964 51.964 0 00-3.32 0c-1.18.037-2.09 1.022-2.09 2.201v.916m7.5 0a48.667 48.667 0 00-7.5 0" /></svg></button>
              <div v-else class="flex items-center gap-1"><button @click="handleDelete(acc.accountId)" class="rounded-lg bg-rose-600/20 px-2 py-1 text-xs text-rose-400 hover:bg-rose-600/30">Confirmar</button><button @click="deleteConfirm = null" class="rounded-lg px-2 py-1 text-xs text-slate-400 hover:text-white">Cancelar</button></div>
            </div></td>
          </tr>
          <tr v-if="filteredAccounts.length === 0"><td colspan="6" class="px-5 py-16 text-center text-sm text-slate-500">{{ searchQuery ? 'Sin resultados' : 'No hay cuentas' }}</td></tr>
        </tbody>
      </table>
      <div v-if="filteredAccounts.length > 0" class="flex items-center justify-between border-t border-slate-800/40 px-5 py-3 text-xs text-slate-500"><span>{{ filteredAccounts.length }} de {{ accounts.length }}</span><span>admindb</span></div>
    </div>

    <ModalDialog :show="showModal" :title="isEditing ? 'Editar Cuenta' : 'Nueva Cuenta'" @close="showModal = false">
      <form @submit.prevent="handleSave" class="space-y-5">
        <div class="grid grid-cols-2 gap-4">
          <div><label class="mb-1.5 block text-sm font-medium text-slate-300">Código *</label><input v-model="form.accountCode" type="text" placeholder="5101-001" class="w-full rounded-xl border border-slate-700 bg-slate-800/50 px-4 py-2.5 text-sm text-white placeholder-slate-500 focus:border-brand-500 focus:outline-none focus:ring-2 focus:ring-brand-500/20" required /></div>
          <div><label class="mb-1.5 block text-sm font-medium text-slate-300">Naturaleza</label><select v-model="form.nature" class="w-full rounded-xl border border-slate-700 bg-slate-800/50 px-4 py-2.5 text-sm text-white focus:border-brand-500 focus:outline-none focus:ring-2 focus:ring-brand-500/20"><option value="Deudora">Deudora</option><option value="Acreedora">Acreedora</option></select></div>
        </div>
        <div><label class="mb-1.5 block text-sm font-medium text-slate-300">Nombre *</label><input v-model="form.accountName" type="text" placeholder="Sueldos y Salarios" class="w-full rounded-xl border border-slate-700 bg-slate-800/50 px-4 py-2.5 text-sm text-white placeholder-slate-500 focus:border-brand-500 focus:outline-none focus:ring-2 focus:ring-brand-500/20" required /></div>
        <div><label class="mb-1.5 block text-sm font-medium text-slate-300">Descripción</label><textarea v-model="form.description" rows="2" placeholder="Opcional..." class="w-full rounded-xl border border-slate-700 bg-slate-800/50 px-4 py-2.5 text-sm text-white placeholder-slate-500 focus:border-brand-500 focus:outline-none focus:ring-2 focus:ring-brand-500/20" /></div>
        <div><label class="mb-1.5 block text-sm font-medium text-slate-300">Nivel</label><select v-model.number="form.level" class="w-full rounded-xl border border-slate-700 bg-slate-800/50 px-4 py-2.5 text-sm text-white focus:border-brand-500 focus:outline-none focus:ring-2 focus:ring-brand-500/20"><option :value="1">1 — Grupo</option><option :value="2">2 — Subgrupo</option><option :value="3">3 — Detalle</option></select></div>
      </form>
      <template #footer>
        <button @click="showModal = false" class="rounded-xl border border-slate-700 px-4 py-2 text-sm text-slate-300 hover:bg-slate-800">Cancelar</button>
        <button @click="handleSave" :disabled="saving" class="rounded-xl bg-brand-600 px-5 py-2 text-sm font-semibold text-white shadow-lg hover:bg-brand-500 disabled:opacity-50">{{ isEditing ? 'Guardar' : 'Crear' }}</button>
      </template>
    </ModalDialog>
  </div>
</template>
