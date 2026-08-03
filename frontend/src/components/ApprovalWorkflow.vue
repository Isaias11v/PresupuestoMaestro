<script setup lang="ts">
import { STATUS_MAP } from '../services/budgetService'

const props = defineProps<{
  status: string
  approvedBy?: string | null
  approvedAt?: string | null
  comments?: string | null
}>()

const steps = [
  { key: 'Draft', label: 'Borrador', icon: `<path stroke-linecap="round" stroke-linejoin="round" d="M16.862 4.487l1.687-1.688a1.875 1.875 0 112.652 2.652L10.582 16.07a4.5 4.5 0 01-1.897 1.13L6 18l.8-2.685a4.5 4.5 0 011.13-1.897l8.932-8.931zm0 0L19.5 7.125" />` },
  { key: 'Pending', label: 'Pendiente', icon: `<path stroke-linecap="round" stroke-linejoin="round" d="M12 6v6h4.5m4.5 0a9 9 0 11-18 0 9 9 0 0118 0z" />` },
  { key: 'Approved', label: 'Autorizado', icon: `<path stroke-linecap="round" stroke-linejoin="round" d="M9 12.75L11.25 15 15 9.75M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />` },
]

function getStepState(stepKey: string): 'completed' | 'current' | 'upcoming' | 'rejected' {
  const order = ['Draft', 'Pending', 'Approved']
  const currentIdx = order.indexOf(props.status)
  const stepIdx = order.indexOf(stepKey)

  if (props.status === 'Rejected') {
    if (stepKey === 'Pending') return 'rejected'
    if (stepKey === 'Draft') return 'completed'
    return 'upcoming'
  }

  if (stepIdx < currentIdx) return 'completed'
  if (stepIdx === currentIdx) return 'current'
  return 'upcoming'
}

function formatDate(d: string | null | undefined): string {
  if (!d) return ''
  return new Date(d).toLocaleDateString('es-MX', { day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' })
}
</script>

<template>
  <div>
    <!-- Steps timeline -->
    <div class="flex items-center gap-0">
      <template v-for="(step, i) in steps" :key="step.key">
        <div class="flex flex-col items-center">
          <div
            :class="[
              'flex h-10 w-10 items-center justify-center rounded-full border-2 transition-all',
              getStepState(step.key) === 'completed' ? 'border-emerald-500 bg-emerald-500/20' : '',
              getStepState(step.key) === 'current' ? 'border-brand-500 bg-brand-500/20 ring-4 ring-brand-500/10' : '',
              getStepState(step.key) === 'rejected' ? 'border-rose-500 bg-rose-500/20' : '',
              getStepState(step.key) === 'upcoming' ? 'border-slate-700 bg-slate-800/50' : '',
            ]"
          >
            <!-- Checkmark for completed -->
            <svg
              v-if="getStepState(step.key) === 'completed'"
              class="h-5 w-5 text-emerald-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5"
            >
              <path stroke-linecap="round" stroke-linejoin="round" d="M4.5 12.75l6 6 9-13.5" />
            </svg>
            <!-- X for rejected -->
            <svg
              v-else-if="getStepState(step.key) === 'rejected'"
              class="h-5 w-5 text-rose-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5"
            >
              <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12" />
            </svg>
            <!-- Step icon -->
            <svg
              v-else
              class="h-5 w-5"
              :class="getStepState(step.key) === 'current' ? 'text-brand-400' : 'text-slate-600'"
              fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5"
              v-html="step.icon"
            />
          </div>
          <span
            class="mt-2 text-xs font-medium"
            :class="[
              getStepState(step.key) === 'completed' ? 'text-emerald-400' : '',
              getStepState(step.key) === 'current' ? 'text-brand-400' : '',
              getStepState(step.key) === 'rejected' ? 'text-rose-400' : '',
              getStepState(step.key) === 'upcoming' ? 'text-slate-600' : '',
            ]"
          >
            {{ step.key === 'Approved' && status === 'Rejected' ? 'Rechazado' : step.label }}
          </span>
        </div>
        <!-- Connector line -->
        <div
          v-if="i < steps.length - 1"
          class="mx-2 mb-6 h-0.5 w-12 rounded-full"
          :class="getStepState(steps[i + 1].key) !== 'upcoming' ? 'bg-emerald-500/50' : 'bg-slate-700'"
        />
      </template>
    </div>

    <!-- Approval info -->
    <div v-if="approvedBy" class="mt-4 rounded-lg border border-slate-700/50 bg-slate-800/30 p-3">
      <div class="flex items-center gap-2 text-xs text-slate-400">
        <svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5">
          <path stroke-linecap="round" stroke-linejoin="round" d="M15.75 6a3.75 3.75 0 11-7.5 0 3.75 3.75 0 017.5 0zM4.501 20.118a7.5 7.5 0 0114.998 0A17.933 17.933 0 0112 21.75c-2.676 0-5.216-.584-7.499-1.632z" />
        </svg>
        <span>{{ status === 'Rejected' ? 'Rechazado' : 'Autorizado' }} por <strong class="text-white">{{ approvedBy }}</strong></span>
        <span v-if="approvedAt" class="text-slate-500">· {{ formatDate(approvedAt) }}</span>
      </div>
      <p v-if="comments" class="mt-2 text-xs text-slate-400 italic">
        "{{ comments }}"
      </p>
    </div>
  </div>
</template>
