<script setup lang="ts">
import { ref, onMounted } from 'vue'
import StatCard from '../components/StatCard.vue'
import { departmentService } from '../services/departmentService'
import { accountService } from '../services/accountService'
import { costCenterService } from '../services/costCenterService'

const stats = ref({
  departments: 0,
  accounts: 0,
  costCenters: 0,
  drafts: 0,
  pending: 0,
  approved: 0,
})

const loading = ref(true)

onMounted(async () => {
  try {
    const [departments, accounts, costCenters] = await Promise.allSettled([
      departmentService.getAll(),
      accountService.getAll(),
      costCenterService.getAll(),
    ])

    if (departments.status === 'fulfilled') stats.value.departments = departments.value.length
    if (accounts.status === 'fulfilled') stats.value.accounts = accounts.value.length
    if (costCenters.status === 'fulfilled') stats.value.costCenters = costCenters.value.length
  } catch {
    // Datos de demostración cuando el backend no está disponible
    stats.value = { departments: 5, accounts: 24, costCenters: 12, drafts: 8, pending: 3, approved: 15 }
  } finally {
    loading.value = false
  }
})

const icons = {
  building: `<path stroke-linecap="round" stroke-linejoin="round" d="M3.75 21h16.5M4.5 3h15M5.25 3v18m13.5-18v18M9 6.75h1.5m-1.5 3h1.5m-1.5 3h1.5m3-6H15m-1.5 3H15m-1.5 3H15M9 21v-3.375c0-.621.504-1.125 1.125-1.125h3.75c.621 0 1.125.504 1.125 1.125V21" />`,
  calculator: `<path stroke-linecap="round" stroke-linejoin="round" d="M15.75 15.75V18m-7.5-6.75h.008v.008H8.25v-.008zm0 2.25h.008v.008H8.25V13.5zm0 2.25h.008v.008H8.25v-.008zm0 2.25h.008v.008H8.25V18zm2.498-6.75h.007v.008h-.007v-.008zm0 2.25h.007v.008h-.007V13.5zm0 2.25h.007v.008h-.007v-.008zm0 2.25h.007v.008h-.007V18zm2.504-6.75h.008v.008h-.008v-.008zm0 2.25h.008v.008h-.008V13.5zm0 2.25h.008v.008h-.008v-.008zm0 2.25h.008v.008h-.008V18zm2.498-6.75h.008v.008h-.008v-.008zm0 2.25h.008v.008h-.008V13.5zM8.25 6h7.5v2.25h-7.5V6zM12 2.25c-1.892 0-3.758.11-5.593.322C5.307 2.7 4.5 3.65 4.5 4.757V19.5a2.25 2.25 0 002.25 2.25h10.5a2.25 2.25 0 002.25-2.25V4.757c0-1.108-.806-2.057-1.907-2.185A48.507 48.507 0 0012 2.25z" />`,
  target: `<path stroke-linecap="round" stroke-linejoin="round" d="M9 12h3.75M9 15h3.75M9 18h3.75m3 .75H18a2.25 2.25 0 002.25-2.25V6.108c0-1.135-.845-2.098-1.976-2.192a48.424 48.424 0 00-1.123-.08m-5.801 0c-.065.21-.1.433-.1.664 0 .414.336.75.75.75h4.5a.75.75 0 00.75-.75 2.25 2.25 0 00-.1-.664m-5.8 0A2.251 2.251 0 0113.5 2.25H15c1.012 0 1.867.668 2.15 1.586m-5.8 0c-.376.023-.75.05-1.124.08C9.095 4.01 8.25 4.973 8.25 6.108V8.25m0 0H4.875c-.621 0-1.125.504-1.125 1.125v11.25c0 .621.504 1.125 1.125 1.125h9.75c.621 0 1.125-.504 1.125-1.125V9.375c0-.621-.504-1.125-1.125-1.125H8.25zM6.75 12h.008v.008H6.75V12zm0 3h.008v.008H6.75V15zm0 3h.008v.008H6.75V18z" />`,
  draft: `<path stroke-linecap="round" stroke-linejoin="round" d="M16.862 4.487l1.687-1.688a1.875 1.875 0 112.652 2.652L10.582 16.07a4.5 4.5 0 01-1.897 1.13L6 18l.8-2.685a4.5 4.5 0 011.13-1.897l8.932-8.931zm0 0L19.5 7.125M18 14v4.75A2.25 2.25 0 0115.75 21H5.25A2.25 2.25 0 013 18.75V8.25A2.25 2.25 0 015.25 6H10" />`,
  pending: `<path stroke-linecap="round" stroke-linejoin="round" d="M12 6v6h4.5m4.5 0a9 9 0 11-18 0 9 9 0 0118 0z" />`,
  approved: `<path stroke-linecap="round" stroke-linejoin="round" d="M9 12.75L11.25 15 15 9.75M21 12c0 1.268-.63 2.39-1.593 3.068a3.745 3.745 0 01-1.043 3.296 3.745 3.745 0 01-3.296 1.043A3.745 3.745 0 0112 21c-1.268 0-2.39-.63-3.068-1.593a3.746 3.746 0 01-3.296-1.043 3.745 3.745 0 01-1.043-3.296A3.745 3.745 0 013 12c0-1.268.63-2.39 1.593-3.068a3.745 3.745 0 011.043-3.296 3.746 3.746 0 013.296-1.043A3.746 3.746 0 0112 3c1.268 0 2.39.63 3.068 1.593a3.746 3.746 0 013.296 1.043 3.746 3.746 0 011.043 3.296A3.745 3.745 0 0121 12z" />`,
}
</script>

<template>
  <div>
    <!-- Welcome Header -->
    <div class="mb-8">
      <h2 class="text-2xl font-bold text-white">
        Bienvenido al Panel de Control
      </h2>
      <p class="mt-1 text-sm text-slate-400">
        Resumen general del sistema presupuestal · Ejercicio {{ new Date().getFullYear() }}
      </p>
    </div>

    <!-- Loading skeleton -->
    <div v-if="loading" class="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3">
      <div v-for="n in 6" :key="n" class="h-32 animate-pulse rounded-2xl bg-slate-800/50" />
    </div>

    <!-- Stats Grid -->
    <div v-else class="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3">
      <StatCard
        title="Departamentos"
        :value="stats.departments"
        subtitle="Registrados en el sistema"
        color="indigo"
        :icon="icons.building"
      />
      <StatCard
        title="Cuentas Contables"
        :value="stats.accounts"
        subtitle="Plan de cuentas activo"
        color="sky"
        :icon="icons.calculator"
      />
      <StatCard
        title="Centros de Costo"
        :value="stats.costCenters"
        subtitle="Clasificación de gasto"
        color="emerald"
        :icon="icons.target"
      />
      <StatCard
        title="Borradores"
        :value="stats.drafts"
        subtitle="Presupuestos en edición"
        color="amber"
        :icon="icons.draft"
      />
      <StatCard
        title="Pendientes"
        :value="stats.pending"
        subtitle="Esperando autorización"
        color="rose"
        :icon="icons.pending"
      />
      <StatCard
        title="Autorizados"
        :value="stats.approved"
        subtitle="Presupuestos aprobados"
        color="emerald"
        :icon="icons.approved"
      />
    </div>

    <!-- Quick Actions -->
    <div class="mt-8">
      <h3 class="mb-4 text-sm font-semibold uppercase tracking-wider text-slate-400">
        Acciones Rápidas
      </h3>
      <div class="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <router-link
          to="/departments"
          class="group flex items-center gap-3 rounded-xl border border-slate-800/50 bg-slate-900/30 p-4 transition-all hover:border-brand-500/30 hover:bg-brand-500/5"
        >
          <div class="flex h-10 w-10 items-center justify-center rounded-lg bg-brand-600/10 text-brand-400 transition-colors group-hover:bg-brand-600/20">
            <svg class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5">
              <path stroke-linecap="round" stroke-linejoin="round" d="M12 4.5v15m7.5-7.5h-15" />
            </svg>
          </div>
          <div>
            <p class="text-sm font-medium text-white">Nuevo Departamento</p>
            <p class="text-xs text-slate-500">Agregar al catálogo</p>
          </div>
        </router-link>

        <router-link
          to="/accounts"
          class="group flex items-center gap-3 rounded-xl border border-slate-800/50 bg-slate-900/30 p-4 transition-all hover:border-brand-500/30 hover:bg-brand-500/5"
        >
          <div class="flex h-10 w-10 items-center justify-center rounded-lg bg-sky-600/10 text-sky-400 transition-colors group-hover:bg-sky-600/20">
            <svg class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5">
              <path stroke-linecap="round" stroke-linejoin="round" d="M12 4.5v15m7.5-7.5h-15" />
            </svg>
          </div>
          <div>
            <p class="text-sm font-medium text-white">Nueva Cuenta</p>
            <p class="text-xs text-slate-500">Plan de cuentas</p>
          </div>
        </router-link>

        <router-link
          to="/cost-centers"
          class="group flex items-center gap-3 rounded-xl border border-slate-800/50 bg-slate-900/30 p-4 transition-all hover:border-brand-500/30 hover:bg-brand-500/5"
        >
          <div class="flex h-10 w-10 items-center justify-center rounded-lg bg-emerald-600/10 text-emerald-400 transition-colors group-hover:bg-emerald-600/20">
            <svg class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5">
              <path stroke-linecap="round" stroke-linejoin="round" d="M12 4.5v15m7.5-7.5h-15" />
            </svg>
          </div>
          <div>
            <p class="text-sm font-medium text-white">Nuevo Centro</p>
            <p class="text-xs text-slate-500">Centro de costo</p>
          </div>
        </router-link>

        <router-link
          to="/budgets"
          class="group flex items-center gap-3 rounded-xl border border-slate-800/50 bg-slate-900/30 p-4 transition-all hover:border-brand-500/30 hover:bg-brand-500/5"
        >
          <div class="flex h-10 w-10 items-center justify-center rounded-lg bg-amber-600/10 text-amber-400 transition-colors group-hover:bg-amber-600/20">
            <svg class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5">
              <path stroke-linecap="round" stroke-linejoin="round" d="M3 13.125C3 12.504 3.504 12 4.125 12h2.25c.621 0 1.125.504 1.125 1.125v6.75C7.5 20.496 6.996 21 6.375 21h-2.25A1.125 1.125 0 013 19.875v-6.75z" />
            </svg>
          </div>
          <div>
            <p class="text-sm font-medium text-white">Ver Presupuestos</p>
            <p class="text-xs text-slate-500">Gestión presupuestal</p>
          </div>
        </router-link>
      </div>
    </div>
  </div>
</template>
