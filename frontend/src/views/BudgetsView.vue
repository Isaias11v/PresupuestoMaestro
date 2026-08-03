<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import BudgetGrid from '../components/BudgetGrid.vue'
import { budgetService, STATUS_MAP, type MasterBudget } from '../services/budgetService'
import { useAuthStore } from '../stores/authStore'

const auth = useAuthStore()

// NOTA: ajusta estas dos lecturas a cómo expone tu authStore el usuario/rol.
// Aquí se asume auth.username (string) y auth.isAdmin (boolean).
const currentUser = computed(() => (auth as unknown as { username?: string }).username ?? 'usuario')
const isAdmin = computed(() => (auth as unknown as { isAdmin?: boolean }).isAdmin ?? false)

const year = ref(new Date().getFullYear())
const budgets = ref<MasterBudget[]>([])
const loading = ref(false)

// Cuadrícula de captura (12 meses)
const amounts = ref<number[]>(Array(12).fill(0))
const form = ref({ accountId: 0, departmentId: 0, costCenterId: 0, annualBudget: 0 })
const annualMatches = computed(() =>
  amounts.value.reduce((s, v) => s + v, 0) === form.value.annualBudget)

async function load() {
  loading.value = true
  try { budgets.value = await budgetService.getByFiscalYear(year.value) }
  finally { loading.value = false }
}

async function create() {
  if (!annualMatches.value) return
  await budgetService.create({
    fiscalYear: year.value,
    accountId: form.value.accountId,
    departmentId: form.value.departmentId,
    costCenterId: form.value.costCenterId,
    annualBudget: form.value.annualBudget,
    createdBy: currentUser.value,
    details: amounts.value.map((monthlyAmount, i) => ({
      month: i + 1, monthlyAmount, notes: null,
    })),
  })
  amounts.value = Array(12).fill(0)
  form.value = { accountId: 0, departmentId: 0, costCenterId: 0, annualBudget: 0 }
  await load()
}

const submit  = async (id: number) => { await budgetService.submit(id, currentUser.value); await load() }
const approve = async (id: number) => { await budgetService.approve(id, currentUser.value); await load() }
const reject  = async (id: number) => { await budgetService.reject(id, currentUser.value); await load() }



onMounted(load)
</script>

<template>
  <div class="space-y-6">
    <div class="flex items-center gap-3">
      <label class="text-sm text-slate-400">Ejercicio</label>
      <input v-model.number="year" type="number"
             class="w-28 rounded-lg bg-slate-800 px-3 py-2 text-white" @change="load" />

    </div>

    <div class="rounded-2xl border border-slate-800 bg-slate-900/30 p-5">
      <h3 class="mb-3 text-sm font-semibold text-white">Captura mensual</h3>

      <div class="mb-4 grid grid-cols-3 gap-3">
        <input v-model.number="form.accountId" type="number" placeholder="ID cuenta"
               class="rounded-lg bg-slate-800 px-3 py-2 text-white" />
        <input v-model.number="form.departmentId" type="number" placeholder="ID departamento"
               class="rounded-lg bg-slate-800 px-3 py-2 text-white" />
        <input v-model.number="form.costCenterId" type="number" placeholder="ID centro de costo"
               class="rounded-lg bg-slate-800 px-3 py-2 text-white" />
      </div>

      <BudgetGrid v-model="amounts" />

      <div class="mt-3 flex items-center gap-3">
        <input v-model.number="form.annualBudget" type="number" placeholder="Presupuesto anual"
               class="w-44 rounded-lg bg-slate-800 px-3 py-2 text-white" />
        <span :class="annualMatches ? 'text-emerald-400' : 'text-rose-400'" class="text-xs">
          {{ annualMatches ? 'Suma cuadrada ✓' : 'La suma mensual no coincide con el anual' }}
        </span>
        <button :disabled="!annualMatches" @click="create"
                class="rounded-lg bg-brand-600 px-4 py-2 text-sm text-white disabled:opacity-40">
          Guardar borrador
        </button>
      </div>
    </div>

    <div class="overflow-hidden rounded-2xl border border-slate-800 bg-slate-900/30">
      <table class="w-full text-left text-sm">
        <thead>
          <tr class="border-b border-slate-800 text-slate-400">
            <th class="px-5 py-3">Cuenta</th>
            <th class="px-5 py-3">Departamento</th>
            <th class="px-5 py-3 text-right">Anual</th>
            <th class="px-5 py-3">Estado</th>
            <th class="px-5 py-3 text-right"></th>
          </tr>
        </thead>
        <tbody class="divide-y divide-slate-800/50">
          <tr v-for="b in budgets" :key="b.masterBudgetId" class="text-slate-200">
            <td class="px-5 py-3">{{ b.accountName ?? b.accountId }}</td>
            <td class="px-5 py-3">{{ b.departmentName ?? b.departmentId }}</td>
            <td class="px-5 py-3 text-right font-mono">{{ b.annualBudget.toFixed(2) }}</td>
            <td class="px-5 py-3">
              <span class="rounded-full px-2 py-0.5 text-xs ring-1" :class="STATUS_MAP[b.status]?.bgClass">
                {{ STATUS_MAP[b.status]?.label ?? b.status }}
              </span>
            </td>
            <td class="px-5 py-3 text-right">
              <button v-if="b.status === 'Draft'" @click="submit(b.masterBudgetId)"
                      class="text-amber-400 hover:underline">Enviar</button>
              <template v-if="b.status === 'Pending' && isAdmin">
                <button @click="approve(b.masterBudgetId)" class="text-emerald-400 hover:underline">Aprobar</button>
                <button @click="reject(b.masterBudgetId)" class="ml-2 text-rose-400 hover:underline">Rechazar</button>
              </template>
            </td>
          </tr>
          <tr v-if="!loading && budgets.length === 0">
            <td colspan="5" class="px-5 py-10 text-center text-slate-500">
              No hay presupuestos para el ejercicio {{ year }}.
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>
