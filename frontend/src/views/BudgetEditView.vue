<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { budgetService, STATUS_MAP, MONTH_SHORT, type MasterBudget } from '../services/budgetService'
import { accountService, type Account } from '../services/accountService'
import { departmentService, type Department } from '../services/departmentService'
import { costCenterService, type CostCenter } from '../services/costCenterService'
import { useAuthStore } from '../stores/authStore'

const auth = useAuthStore()
const currentUser = computed(() => (auth as unknown as { username?: string }).username ?? 'usuario')

// ── Data ──────────────────────────────────────────────────
const budgets = ref<MasterBudget[]>([])
const accounts = ref<Account[]>([])
const departments = ref<Department[]>([])
const costCenters = ref<CostCenter[]>([])
const loading = ref(false)
const saving = ref(false)
const successMsg = ref('')
const errorMsg = ref('')

// ── Filters ───────────────────────────────────────────────
const filterYear = ref(new Date().getFullYear())
const filterSearch = ref('')
const filterStatus = ref('all')

const filteredBudgets = computed(() => {
  let list = budgets.value
  if (filterStatus.value !== 'all') {
    list = list.filter(b => b.status === filterStatus.value)
  }
  if (filterSearch.value.trim()) {
    const q = filterSearch.value.toLowerCase()
    list = list.filter(b =>
      (b.accountName ?? '').toLowerCase().includes(q) ||
      (b.departmentName ?? '').toLowerCase().includes(q) ||
      (b.costCenterName ?? '').toLowerCase().includes(q) ||
      String(b.accountId).includes(q) ||
      String(b.departmentId).includes(q)
    )
  }
  return list
})

// ── Edit Modal ────────────────────────────────────────────
const editingBudget = ref<MasterBudget | null>(null)
const showModal = ref(false)
const editForm = ref({
  fiscalYear: 0,
  accountId: 0,
  departmentId: 0,
  costCenterId: 0,
  annualBudget: 0,
  months: Array(12).fill(0) as number[],
})

const monthlySum = computed(() => editForm.value.months.reduce((s, v) => s + v, 0))
const sumMatches = computed(() => Math.abs(monthlySum.value - editForm.value.annualBudget) < 0.01)

// ── Delete confirm ────────────────────────────────────────
const deletingId = ref<number | null>(null)
const showDeleteConfirm = ref(false)

// ── Helpers ───────────────────────────────────────────────
function fmt(n: number): string {
  return n.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
}

function getAccountName(id: number): string {
  const a = accounts.value.find(x => x.accountId === id)
  return a ? `${a.accountCode} - ${a.accountName}` : String(id)
}

function getDeptName(id: number): string {
  const d = departments.value.find(x => x.departmentId === id)
  return d ? d.departmentName : String(id)
}

function getCCName(id: number): string {
  const cc = costCenters.value.find(x => x.costCenterId === id)
  return cc ? `${cc.costCenterCode} - ${cc.costCenterName}` : String(id)
}

function getMonthAmount(b: MasterBudget, month: number): number {
  const detail = b.details?.find(d => d.month === month)
  return detail?.monthlyAmount ?? 0
}

// ── Data loading ──────────────────────────────────────────
async function loadBudgets() {
  loading.value = true
  try {
    budgets.value = await budgetService.getByFiscalYear(filterYear.value)
  } catch {
    errorMsg.value = 'Error al cargar presupuestos.'
  } finally {
    loading.value = false
  }
}

async function loadCatalogs() {
  try {
    const [a, d, cc] = await Promise.all([
      accountService.getAll(),
      departmentService.getAll(),
      costCenterService.getAll(),
    ])
    accounts.value = a
    departments.value = d
    costCenters.value = cc
  } catch {
    errorMsg.value = 'Error al cargar catálogos.'
  }
}

watch(filterYear, () => loadBudgets())

// ── Open edit modal ───────────────────────────────────────
function openEdit(b: MasterBudget) {
  editingBudget.value = b
  editForm.value = {
    fiscalYear: b.fiscalYear,
    accountId: b.accountId,
    departmentId: b.departmentId,
    costCenterId: b.costCenterId,
    annualBudget: b.annualBudget,
    months: Array.from({ length: 12 }, (_, i) => getMonthAmount(b, i + 1)),
  }
  errorMsg.value = ''
  successMsg.value = ''
  showModal.value = true
}

function closeModal() {
  showModal.value = false
  editingBudget.value = null
}

// ── Auto-calculate annual from months ─────────────────────
function recalcAnnual() {
  editForm.value.annualBudget = Math.round(monthlySum.value * 100) / 100
}

// ── Save ──────────────────────────────────────────────────
async function saveEdit() {
  if (!editingBudget.value) return
  if (!sumMatches.value) {
    errorMsg.value = 'La suma mensual no coincide con el presupuesto anual.'
    return
  }
  saving.value = true
  errorMsg.value = ''
  try {
    await budgetService.update(editingBudget.value.masterBudgetId, {
      fiscalYear: editForm.value.fiscalYear,
      accountId: editForm.value.accountId,
      departmentId: editForm.value.departmentId,
      costCenterId: editForm.value.costCenterId,
      annualBudget: editForm.value.annualBudget,
      modifiedBy: currentUser.value,
      details: editForm.value.months.map((amount, i) => ({
        month: i + 1,
        monthlyAmount: amount,
        notes: null,
      })),
    })
    successMsg.value = 'Presupuesto actualizado correctamente.'
    closeModal()
    await loadBudgets()
    setTimeout(() => (successMsg.value = ''), 4000)
  } catch (err: unknown) {
    const axiosErr = err as { response?: { data?: { mensaje?: string } }; message?: string }
    errorMsg.value = axiosErr.response?.data?.mensaje || axiosErr.message || 'Error al guardar.'
  } finally {
    saving.value = false
  }
}

// ── Delete ────────────────────────────────────────────────
function confirmDelete(id: number) {
  deletingId.value = id
  showDeleteConfirm.value = true
}

async function doDelete() {
  if (!deletingId.value) return
  saving.value = true
  errorMsg.value = ''
  try {
    await budgetService.deleteBudget(deletingId.value)
    successMsg.value = 'Presupuesto eliminado correctamente.'
    showDeleteConfirm.value = false
    deletingId.value = null
    await loadBudgets()
    setTimeout(() => (successMsg.value = ''), 4000)
  } catch (err: unknown) {
    const axiosErr = err as { response?: { data?: { mensaje?: string } }; message?: string }
    errorMsg.value = axiosErr.response?.data?.mensaje || axiosErr.message || 'Error al eliminar.'
  } finally {
    saving.value = false
  }
}

onMounted(async () => {
  await Promise.all([loadBudgets(), loadCatalogs()])
})
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div>
      <h2 class="text-2xl font-bold text-white">Editar Presupuestos</h2>
      <p class="mt-1 text-sm text-slate-400">
        Consulta y modifica individualmente los presupuestos cargados
      </p>
    </div>

    <!-- Success message -->
    <transition name="fade">
      <div v-if="successMsg" class="flex items-center gap-2 rounded-xl border border-emerald-500/30 bg-emerald-500/5 px-4 py-3">
        <svg class="h-5 w-5 text-emerald-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
          <path stroke-linecap="round" stroke-linejoin="round" d="M9 12.75L11.25 15 15 9.75M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
        </svg>
        <span class="text-sm font-medium text-emerald-400">{{ successMsg }}</span>
      </div>
    </transition>

    <!-- Error message -->
    <transition name="fade">
      <div v-if="errorMsg && !showModal" class="flex items-center gap-2 rounded-xl border border-rose-500/30 bg-rose-500/5 px-4 py-3">
        <svg class="h-5 w-5 text-rose-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
          <path stroke-linecap="round" stroke-linejoin="round" d="M12 9v3.75m9-.75a9 9 0 11-18 0 9 9 0 0118 0zm-9 3.75h.008v.008H12v-.008z" />
        </svg>
        <span class="text-sm font-medium text-rose-400">{{ errorMsg }}</span>
      </div>
    </transition>

    <!-- Filters Bar -->
    <div class="flex flex-wrap items-center gap-3 rounded-xl border border-slate-800/60 bg-slate-900/40 p-4">
      <!-- Year -->
      <div class="flex items-center gap-2">
        <label class="text-xs font-medium text-slate-500">Ejercicio</label>
        <input
          v-model.number="filterYear"
          type="number"
          class="w-24 rounded-lg border border-slate-700/50 bg-slate-800/80 px-3 py-2 text-sm text-white outline-none transition-colors focus:border-brand-500/50 focus:ring-1 focus:ring-brand-500/20"
        />
      </div>

      <!-- Search -->
      <div class="relative flex-1 min-w-[200px]">
        <svg class="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-500" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
          <path stroke-linecap="round" stroke-linejoin="round" d="M21 21l-5.197-5.197m0 0A7.5 7.5 0 105.196 5.196a7.5 7.5 0 0010.607 10.607z" />
        </svg>
        <input
          v-model="filterSearch"
          type="text"
          placeholder="Buscar por cuenta, departamento, centro de costo..."
          class="w-full rounded-lg border border-slate-700/50 bg-slate-800/80 py-2 pr-3 pl-9 text-sm text-white placeholder-slate-500 outline-none transition-colors focus:border-brand-500/50 focus:ring-1 focus:ring-brand-500/20"
        />
      </div>

      <!-- Status filter -->
      <div class="flex items-center gap-2">
        <label class="text-xs font-medium text-slate-500">Estado</label>
        <select
          v-model="filterStatus"
          class="rounded-lg border border-slate-700/50 bg-slate-800/80 px-3 py-2 text-sm text-white outline-none transition-colors focus:border-brand-500/50 focus:ring-1 focus:ring-brand-500/20"
        >
          <option value="all">Todos</option>
          <option value="Draft">Borrador</option>
          <option value="Pending">Pendiente</option>
          <option value="Approved">Autorizado</option>
          <option value="Rejected">Rechazado</option>
        </select>
      </div>

      <!-- Count pill -->
      <div class="flex items-center gap-1.5 rounded-full bg-slate-800/80 px-3 py-1.5 text-xs text-slate-400">
        <svg class="h-3.5 w-3.5 text-brand-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
          <path stroke-linecap="round" stroke-linejoin="round" d="M3.75 12h16.5m-16.5 3.75h16.5M3.75 19.5h16.5M5.625 4.5h12.75a1.875 1.875 0 010 3.75H5.625a1.875 1.875 0 010-3.75z" />
        </svg>
        {{ filteredBudgets.length }} registro{{ filteredBudgets.length !== 1 ? 's' : '' }}
      </div>
    </div>

    <!-- Loading state -->
    <div v-if="loading" class="flex items-center justify-center py-20">
      <div class="flex items-center gap-3">
        <svg class="h-6 w-6 animate-spin text-brand-400" fill="none" viewBox="0 0 24 24">
          <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
          <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
        </svg>
        <span class="text-sm text-slate-400">Cargando presupuestos...</span>
      </div>
    </div>

    <!-- Main Table -->
    <div v-else class="overflow-hidden rounded-2xl border border-slate-800/60 bg-slate-900/30">
      <div class="overflow-x-auto">
        <table class="w-full text-left text-xs">
          <thead>
            <tr class="border-b border-slate-800 bg-slate-800/30">
              <th class="sticky left-0 z-10 bg-slate-800/90 px-4 py-3 text-slate-400 font-semibold">Cuenta</th>
              <th class="px-3 py-3 text-slate-400 font-semibold">Departamento</th>
              <th class="px-3 py-3 text-slate-400 font-semibold">Centro Costo</th>
              <th class="px-3 py-3 text-right text-slate-400 font-semibold">Anual</th>
              <th v-for="m in MONTH_SHORT" :key="m" class="px-2 py-3 text-right text-slate-400 font-semibold whitespace-nowrap">{{ m }}</th>
              <th class="px-3 py-3 text-center text-slate-400 font-semibold">Estado</th>
              <th class="px-3 py-3 text-center text-slate-400 font-semibold">Acciones</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-slate-800/40">
            <tr
              v-for="b in filteredBudgets"
              :key="b.masterBudgetId"
              class="transition-colors hover:bg-slate-800/30"
            >
              <!-- Account -->
              <td class="sticky left-0 z-10 bg-slate-900/90 px-4 py-3">
                <div class="max-w-[180px]">
                  <p class="truncate text-sm font-medium text-white">{{ b.accountName ?? b.accountId }}</p>
                </div>
              </td>
              <!-- Department -->
              <td class="px-3 py-3 text-slate-300">{{ b.departmentName ?? b.departmentId }}</td>
              <!-- CostCenter -->
              <td class="px-3 py-3 text-slate-300">{{ b.costCenterName ?? b.costCenterId }}</td>
              <!-- Annual -->
              <td class="px-3 py-3 text-right font-mono text-sm font-semibold text-white">{{ fmt(b.annualBudget) }}</td>
              <!-- 12 months -->
              <td v-for="m in 12" :key="m" class="px-2 py-3 text-right font-mono text-slate-400">
                {{ fmt(getMonthAmount(b, m)) }}
              </td>
              <!-- Status -->
              <td class="px-3 py-3 text-center">
                <span
                  class="inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-medium ring-1"
                  :class="STATUS_MAP[b.status]?.bgClass ?? 'bg-slate-500/10 text-slate-400 ring-slate-500/20'"
                >
                  {{ STATUS_MAP[b.status]?.label ?? b.status }}
                </span>
              </td>
              <!-- Actions -->
              <td class="px-3 py-3 text-center">
                <div class="flex items-center justify-center gap-1">
                  <button
                    v-if="b.status === 'Draft'"
                    @click="openEdit(b)"
                    class="group flex h-8 w-8 items-center justify-center rounded-lg transition-all duration-200 hover:bg-brand-600/15"
                    title="Editar"
                  >
                    <svg class="h-4 w-4 text-slate-500 transition-colors group-hover:text-brand-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M16.862 4.487l1.687-1.688a1.875 1.875 0 112.652 2.652L10.582 16.07a4.5 4.5 0 01-1.897 1.13L6 18l.8-2.685a4.5 4.5 0 011.13-1.897l8.932-8.931zm0 0L19.5 7.125M18 14v4.75A2.25 2.25 0 0115.75 21H5.25A2.25 2.25 0 013 18.75V8.25A2.25 2.25 0 015.25 6H10" />
                    </svg>
                  </button>
                  <button
                    v-if="b.status === 'Draft'"
                    @click="confirmDelete(b.masterBudgetId)"
                    class="group flex h-8 w-8 items-center justify-center rounded-lg transition-all duration-200 hover:bg-rose-600/15"
                    title="Eliminar"
                  >
                    <svg class="h-4 w-4 text-slate-500 transition-colors group-hover:text-rose-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M14.74 9l-.346 9m-4.788 0L9.26 9m9.968-3.21c.342.052.682.107 1.022.166m-1.022-.165L18.16 19.673a2.25 2.25 0 01-2.244 2.077H8.084a2.25 2.25 0 01-2.244-2.077L4.772 5.79m14.456 0a48.108 48.108 0 00-3.478-.397m-12 .562c.34-.059.68-.114 1.022-.165m0 0a48.11 48.11 0 013.478-.397m7.5 0v-.916c0-1.18-.91-2.164-2.09-2.201a51.964 51.964 0 00-3.32 0c-1.18.037-2.09 1.022-2.09 2.201v.916m7.5 0a48.667 48.667 0 00-7.5 0" />
                    </svg>
                  </button>
                  <span v-if="b.status !== 'Draft'" class="text-xs text-slate-600 italic">Bloqueado</span>
                </div>
              </td>
            </tr>
            <tr v-if="!loading && filteredBudgets.length === 0">
              <td :colspan="17" class="px-5 py-16 text-center">
                <div class="flex flex-col items-center gap-2">
                  <svg class="h-10 w-10 text-slate-700" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1">
                    <path stroke-linecap="round" stroke-linejoin="round" d="M19.5 14.25v-2.625a3.375 3.375 0 00-3.375-3.375h-1.5A1.125 1.125 0 0113.5 7.125v-1.5a3.375 3.375 0 00-3.375-3.375H8.25m0 12.75h7.5m-7.5 3H12M10.5 2.25H5.625c-.621 0-1.125.504-1.125 1.125v17.25c0 .621.504 1.125 1.125 1.125h12.75c.621 0 1.125-.504 1.125-1.125V11.25a9 9 0 00-9-9z" />
                  </svg>
                  <p class="text-sm text-slate-500">No hay presupuestos para el ejercicio {{ filterYear }}.</p>
                  <p class="text-xs text-slate-600">Importa un archivo Excel o crea un presupuesto manualmente.</p>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- ═══════════ EDIT MODAL ═══════════ -->
    <teleport to="body">
      <transition name="fade">
        <div v-if="showModal" class="fixed inset-0 z-50 flex items-center justify-center p-4">
          <!-- Backdrop -->
          <div class="absolute inset-0 bg-black/60 backdrop-blur-sm" @click="closeModal" />

          <!-- Modal Content -->
          <div class="relative z-10 w-full max-w-4xl overflow-hidden rounded-2xl border border-slate-700/50 bg-slate-900 shadow-2xl shadow-black/40">
            <!-- Modal Header -->
            <div class="flex items-center justify-between border-b border-slate-800/60 px-6 py-4">
              <div>
                <h3 class="text-lg font-bold text-white">Editar Presupuesto</h3>
                <p class="mt-0.5 text-xs text-slate-500">
                  ID #{{ editingBudget?.masterBudgetId }} · Solo se pueden editar presupuestos en borrador
                </p>
              </div>
              <button @click="closeModal" class="flex h-8 w-8 items-center justify-center rounded-lg text-slate-500 transition-colors hover:bg-slate-800 hover:text-white">
                <svg class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                  <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12" />
                </svg>
              </button>
            </div>

            <!-- Modal Body -->
            <div class="max-h-[75vh] overflow-y-auto p-6 space-y-5">
              <!-- Error inside modal -->
              <div v-if="errorMsg" class="flex items-center gap-2 rounded-xl border border-rose-500/30 bg-rose-500/5 px-4 py-3">
                <svg class="h-4 w-4 text-rose-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                  <path stroke-linecap="round" stroke-linejoin="round" d="M12 9v3.75m9-.75a9 9 0 11-18 0 9 9 0 0118 0zm-9 3.75h.008v.008H12v-.008z" />
                </svg>
                <span class="text-sm text-rose-400">{{ errorMsg }}</span>
              </div>

              <!-- Catalog fields -->
              <div class="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
                <!-- Fiscal Year -->
                <div>
                  <label class="mb-1.5 block text-xs font-medium text-slate-400">Ejercicio</label>
                  <input
                    v-model.number="editForm.fiscalYear"
                    type="number"
                    class="w-full rounded-lg border border-slate-700/50 bg-slate-800/80 px-3 py-2.5 text-sm text-white outline-none transition-colors focus:border-brand-500/50 focus:ring-1 focus:ring-brand-500/20"
                  />
                </div>

                <!-- Account -->
                <div>
                  <label class="mb-1.5 block text-xs font-medium text-slate-400">Cuenta Contable</label>
                  <select
                    v-model.number="editForm.accountId"
                    class="w-full rounded-lg border border-slate-700/50 bg-slate-800/80 px-3 py-2.5 text-sm text-white outline-none transition-colors focus:border-brand-500/50 focus:ring-1 focus:ring-brand-500/20"
                  >
                    <option v-for="a in accounts.filter(x => x.isActive)" :key="a.accountId" :value="a.accountId">
                      {{ a.accountCode }} — {{ a.accountName }}
                    </option>
                  </select>
                </div>

                <!-- Department -->
                <div>
                  <label class="mb-1.5 block text-xs font-medium text-slate-400">Departamento</label>
                  <select
                    v-model.number="editForm.departmentId"
                    class="w-full rounded-lg border border-slate-700/50 bg-slate-800/80 px-3 py-2.5 text-sm text-white outline-none transition-colors focus:border-brand-500/50 focus:ring-1 focus:ring-brand-500/20"
                  >
                    <option v-for="d in departments.filter(x => x.isActive)" :key="d.departmentId" :value="d.departmentId">
                      {{ d.departmentCode }} — {{ d.departmentName }}
                    </option>
                  </select>
                </div>

                <!-- Cost Center -->
                <div>
                  <label class="mb-1.5 block text-xs font-medium text-slate-400">Centro de Costo</label>
                  <select
                    v-model.number="editForm.costCenterId"
                    class="w-full rounded-lg border border-slate-700/50 bg-slate-800/80 px-3 py-2.5 text-sm text-white outline-none transition-colors focus:border-brand-500/50 focus:ring-1 focus:ring-brand-500/20"
                  >
                    <option v-for="cc in costCenters.filter(x => x.isActive)" :key="cc.costCenterId" :value="cc.costCenterId">
                      {{ cc.costCenterCode }} — {{ cc.costCenterName }}
                    </option>
                  </select>
                </div>
              </div>

              <!-- Monthly Grid -->
              <div>
                <div class="mb-3 flex items-center justify-between">
                  <h4 class="text-sm font-semibold text-white">Distribución Mensual</h4>
                  <button
                    @click="recalcAnnual"
                    class="flex items-center gap-1.5 rounded-lg border border-slate-700/50 px-3 py-1.5 text-xs font-medium text-slate-400 transition-colors hover:border-brand-500/40 hover:text-brand-400"
                  >
                    <svg class="h-3.5 w-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M15.75 15.75V18m-7.5-6.75h.008v.008H8.25v-.008zm0 2.25h.008v.008H8.25V13.5zm0 2.25h.008v.008H8.25v-.008zm0 2.25h.008v.008H8.25V18zm2.498-6.75h.007v.008h-.007v-.008zm0 2.25h.007v.008h-.007V13.5zm0 2.25h.007v.008h-.007v-.008zm0 2.25h.007v.008h-.007V18zm2.504-6.75h.008v.008h-.008v-.008zm0 2.25h.008v.008h-.008V13.5zm0 2.25h.008v.008h-.008v-.008zm0 2.25h.008v.008h-.008V18zm2.498-6.75h.008v.008h-.008v-.008zm0 2.25h.008v.008h-.008V13.5z" />
                    </svg>
                    Recalcular anual
                  </button>
                </div>
                <div class="grid grid-cols-3 gap-3 sm:grid-cols-4 lg:grid-cols-6">
                  <div v-for="(m, i) in MONTH_SHORT" :key="m">
                    <label class="mb-1 block text-[10px] font-semibold uppercase tracking-wider text-slate-500">{{ m }}</label>
                    <input
                      v-model.number="editForm.months[i]"
                      type="number"
                      step="0.01"
                      min="0"
                      class="w-full rounded-lg border border-slate-700/50 bg-slate-800/80 px-3 py-2 text-right font-mono text-sm text-white outline-none transition-colors focus:border-brand-500/50 focus:ring-1 focus:ring-brand-500/20"
                    />
                  </div>
                </div>
              </div>

              <!-- Annual Budget + Validation -->
              <div class="flex flex-wrap items-center gap-4 rounded-xl border border-slate-800/60 bg-slate-800/20 p-4">
                <div>
                  <label class="mb-1.5 block text-xs font-medium text-slate-400">Presupuesto Anual</label>
                  <input
                    v-model.number="editForm.annualBudget"
                    type="number"
                    step="0.01"
                    class="w-48 rounded-lg border border-slate-700/50 bg-slate-800/80 px-3 py-2.5 text-right font-mono text-sm font-semibold text-white outline-none transition-colors focus:border-brand-500/50 focus:ring-1 focus:ring-brand-500/20"
                  />
                </div>
                <div class="flex items-center gap-4 text-sm">
                  <div>
                    <p class="text-[10px] font-semibold uppercase tracking-wider text-slate-500">Σ Meses</p>
                    <p class="font-mono font-semibold" :class="sumMatches ? 'text-emerald-400' : 'text-rose-400'">
                      {{ fmt(monthlySum) }}
                    </p>
                  </div>
                  <div>
                    <p class="text-[10px] font-semibold uppercase tracking-wider text-slate-500">Diferencia</p>
                    <p class="font-mono font-semibold" :class="sumMatches ? 'text-emerald-400' : 'text-rose-400'">
                      {{ fmt(Math.abs(monthlySum - editForm.annualBudget)) }}
                    </p>
                  </div>
                  <div class="flex items-center gap-1.5">
                    <span v-if="sumMatches" class="flex h-6 w-6 items-center justify-center rounded-full bg-emerald-500/15 text-emerald-400">
                      <svg class="h-3.5 w-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="3">
                        <path stroke-linecap="round" stroke-linejoin="round" d="M4.5 12.75l6 6 9-13.5" />
                      </svg>
                    </span>
                    <span v-else class="flex h-6 w-6 items-center justify-center rounded-full bg-rose-500/15 text-rose-400">
                      <svg class="h-3.5 w-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="3">
                        <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12" />
                      </svg>
                    </span>
                    <span class="text-xs font-medium" :class="sumMatches ? 'text-emerald-400' : 'text-rose-400'">
                      {{ sumMatches ? 'Cuadra' : 'No cuadra' }}
                    </span>
                  </div>
                </div>
              </div>
            </div>

            <!-- Modal Footer -->
            <div class="flex items-center justify-end gap-3 border-t border-slate-800/60 px-6 py-4">
              <button
                @click="closeModal"
                class="rounded-lg border border-slate-700/50 px-4 py-2.5 text-sm font-medium text-slate-400 transition-colors hover:border-slate-600 hover:text-white"
              >
                Cancelar
              </button>
              <button
                @click="saveEdit"
                :disabled="!sumMatches || saving"
                class="flex items-center gap-2 rounded-lg bg-brand-600 px-5 py-2.5 text-sm font-semibold text-white shadow-lg shadow-brand-600/20 transition-all hover:bg-brand-500 hover:shadow-brand-500/30 disabled:opacity-40 disabled:shadow-none"
              >
                <svg v-if="saving" class="h-4 w-4 animate-spin" fill="none" viewBox="0 0 24 24">
                  <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
                  <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
                </svg>
                <svg v-else class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                  <path stroke-linecap="round" stroke-linejoin="round" d="M4.5 12.75l6 6 9-13.5" />
                </svg>
                {{ saving ? 'Guardando...' : 'Guardar cambios' }}
              </button>
            </div>
          </div>
        </div>
      </transition>
    </teleport>

    <!-- ═══════════ DELETE CONFIRM MODAL ═══════════ -->
    <teleport to="body">
      <transition name="fade">
        <div v-if="showDeleteConfirm" class="fixed inset-0 z-50 flex items-center justify-center p-4">
          <div class="absolute inset-0 bg-black/60 backdrop-blur-sm" @click="showDeleteConfirm = false" />
          <div class="relative z-10 w-full max-w-md overflow-hidden rounded-2xl border border-slate-700/50 bg-slate-900 shadow-2xl shadow-black/40">
            <div class="p-6 text-center">
              <div class="mx-auto mb-4 flex h-14 w-14 items-center justify-center rounded-full bg-rose-600/15">
                <svg class="h-7 w-7 text-rose-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5">
                  <path stroke-linecap="round" stroke-linejoin="round" d="M12 9v3.75m-9.303 3.376c-.866 1.5.217 3.374 1.948 3.374h14.71c1.73 0 2.813-1.874 1.948-3.374L13.949 3.378c-.866-1.5-3.032-1.5-3.898 0L2.697 16.126zM12 15.75h.007v.008H12v-.008z" />
                </svg>
              </div>
              <h3 class="text-lg font-bold text-white">¿Eliminar presupuesto?</h3>
              <p class="mt-2 text-sm text-slate-400">
                Esta acción desactivará el presupuesto. No se puede deshacer.
              </p>
            </div>
            <div class="flex items-center justify-center gap-3 border-t border-slate-800/60 px-6 py-4">
              <button
                @click="showDeleteConfirm = false"
                class="rounded-lg border border-slate-700/50 px-4 py-2.5 text-sm font-medium text-slate-400 transition-colors hover:border-slate-600 hover:text-white"
              >
                Cancelar
              </button>
              <button
                @click="doDelete"
                :disabled="saving"
                class="flex items-center gap-2 rounded-lg bg-rose-600 px-5 py-2.5 text-sm font-semibold text-white shadow-lg shadow-rose-600/20 transition-all hover:bg-rose-500 hover:shadow-rose-500/30 disabled:opacity-40"
              >
                <svg v-if="saving" class="h-4 w-4 animate-spin" fill="none" viewBox="0 0 24 24">
                  <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
                  <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
                </svg>
                {{ saving ? 'Eliminando...' : 'Sí, eliminar' }}
              </button>
            </div>
          </div>
        </div>
      </transition>
    </teleport>
  </div>
</template>
