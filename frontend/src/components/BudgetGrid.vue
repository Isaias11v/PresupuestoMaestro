<script setup lang="ts">
import { ref, computed, watch } from 'vue'
import { MONTH_SHORT } from '../services/budgetService'

const props = defineProps<{
  modelValue: number[]
  readonly?: boolean
}>()

const emit = defineEmits<{
  'update:modelValue': [value: number[]]
}>()

const editingCell = ref<number | null>(null)
const editValue = ref('')

const amounts = computed(() => props.modelValue)
const total = computed(() => amounts.value.reduce((s, v) => s + v, 0))

function startEdit(monthIndex: number) {
  if (props.readonly) return
  editingCell.value = monthIndex
  editValue.value = amounts.value[monthIndex]?.toString() || '0'
  setTimeout(() => {
    const input = document.getElementById(`grid-cell-${monthIndex}`)
    if (input) (input as HTMLInputElement).select()
  }, 0)
}

function commitEdit(monthIndex: number) {
  const parsed = parseFloat(editValue.value) || 0
  const newAmounts = [...amounts.value]
  newAmounts[monthIndex] = Math.round(parsed * 100) / 100
  emit('update:modelValue', newAmounts)
  editingCell.value = null
}

function handleKeydown(e: KeyboardEvent, monthIndex: number) {
  if (e.key === 'Enter' || e.key === 'Tab') {
    e.preventDefault()
    commitEdit(monthIndex)
    // Move to next cell
    if (monthIndex < 11) {
      setTimeout(() => startEdit(monthIndex + 1), 50)
    }
  } else if (e.key === 'Escape') {
    editingCell.value = null
  }
}

function distributeEvenly() {
  if (props.readonly) return
  const avg = Math.floor(total.value / 12 * 100) / 100
  const remainder = Math.round((total.value - avg * 12) * 100) / 100
  const newAmounts = Array(12).fill(avg)
  newAmounts[11] = Math.round((avg + remainder) * 100) / 100
  emit('update:modelValue', newAmounts)
}

function clearAll() {
  if (props.readonly) return
  emit('update:modelValue', Array(12).fill(0))
}

function formatCurrency(value: number): string {
  return new Intl.NumberFormat('es-MX', {
    style: 'currency', currency: 'MXN',
    minimumFractionDigits: 2,
  }).format(value)
}
</script>

<template>
  <div>
    <!-- Quick Actions -->
    <div v-if="!readonly" class="mb-3 flex items-center gap-2">
      <button
        @click="distributeEvenly"
        class="rounded-lg border border-slate-700 px-3 py-1.5 text-xs font-medium text-slate-300 transition-colors hover:bg-slate-800 hover:text-white"
        title="Distribuir el total actual en partes iguales"
      >
        <svg class="mr-1 inline h-3.5 w-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
          <path stroke-linecap="round" stroke-linejoin="round" d="M3 7.5L7.5 3m0 0L12 7.5M7.5 3v13.5m13.5 0L16.5 21m0 0L12 16.5m4.5 4.5V7.5" />
        </svg>
        Distribuir
      </button>
      <button
        @click="clearAll"
        class="rounded-lg border border-slate-700 px-3 py-1.5 text-xs font-medium text-slate-300 transition-colors hover:bg-slate-800 hover:text-white"
      >
        Limpiar
      </button>
      <span class="ml-auto text-xs text-slate-500">
        Haz clic en una celda para editar · Tab/Enter para avanzar
      </span>
    </div>

    <!-- Grid -->
    <div class="overflow-x-auto rounded-xl border border-slate-700/50">
      <table class="w-full text-sm">
        <thead>
          <tr class="bg-slate-800/40">
            <th
              v-for="(month, i) in MONTH_SHORT"
              :key="i"
              class="border-r border-slate-700/30 px-2 py-2.5 text-center text-xs font-semibold uppercase tracking-wider text-slate-400 last:border-r-0"
              :class="i === new Date().getMonth() ? 'bg-brand-600/10 text-brand-400' : ''"
            >
              {{ month }}
            </th>
            <th class="bg-slate-800/60 px-3 py-2.5 text-center text-xs font-bold uppercase tracking-wider text-white">
              Total
            </th>
          </tr>
        </thead>
        <tbody>
          <tr>
            <td
              v-for="(amount, i) in amounts"
              :key="i"
              class="border-r border-t border-slate-700/30 last:border-r-0"
              :class="[
                i === new Date().getMonth() ? 'bg-brand-600/5' : '',
                !readonly ? 'cursor-pointer hover:bg-slate-800/50' : '',
              ]"
              @dblclick="startEdit(i)"
              @click="startEdit(i)"
            >
              <!-- Edit mode -->
              <input
                v-if="editingCell === i"
                :id="`grid-cell-${i}`"
                v-model="editValue"
                type="number"
                step="0.01"
                min="0"
                class="w-full border-0 bg-brand-600/10 px-2 py-2.5 text-right text-sm font-medium text-white outline-none ring-2 ring-brand-500/50"
                @blur="commitEdit(i)"
                @keydown="handleKeydown($event, i)"
              />
              <!-- Display mode -->
              <div
                v-else
                class="px-2 py-2.5 text-right font-mono text-sm transition-colors"
                :class="amount > 0 ? 'text-white' : 'text-slate-600'"
              >
                {{ amount > 0 ? formatCurrency(amount) : '$0.00' }}
              </div>
            </td>
            <!-- Total -->
            <td class="border-t border-slate-700/30 bg-slate-800/40 px-3 py-2.5 text-right">
              <span class="font-mono text-sm font-bold" :class="total > 0 ? 'text-brand-400' : 'text-slate-500'">
                {{ formatCurrency(total) }}
              </span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>
