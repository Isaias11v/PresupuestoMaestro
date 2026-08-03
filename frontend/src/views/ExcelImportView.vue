<script setup lang="ts">
import { ref, computed } from 'vue'
import * as XLSX from 'xlsx'
import { budgetService } from '../services/budgetService'
import { useAuthStore } from '../stores/authStore'

const auth = useAuthStore()
const currentUser = computed(() => (auth as unknown as { username?: string }).username ?? 'usuario')

// ── State ──────────────────────────────────────────────
interface PreviewRow {
  rowNumber: number
  fiscalYear: number
  accountCode: string
  departmentCode: string
  costCenterCode: string
  annualBudget: number
  months: number[]
  sumOk: boolean
  hasEmpty: boolean
}

interface ImportResult {
  inserted: number
  failed: number
  details: { rowNumber: number; inserted: boolean; error: string | null }[]
  formatErrors: string[]
}

const file = ref<File | null>(null)
const fileName = ref('')
const isDragging = ref(false)
const previewRows = ref<PreviewRow[]>([])
const parseErrors = ref<string[]>([])
const importing = ref(false)
const importResult = ref<ImportResult | null>(null)
const importError = ref('')

// Step tracking
const step = ref<'upload' | 'preview' | 'result'>('upload')

const MONTH_NAMES = ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic']

const EXPECTED_HEADERS = [
  'ejercicio', 'cuenta', 'departamento', 'centro_costo', 'presupuesto_anual',
  'ene', 'feb', 'mar', 'abr', 'may', 'jun', 'jul', 'ago', 'sep', 'oct', 'nov', 'dic',
]

// ── Computed validations ───────────────────────────────
const totalValid = computed(() => previewRows.value.filter(r => r.sumOk && !r.hasEmpty).length)
const totalInvalid = computed(() => previewRows.value.filter(r => !r.sumOk || r.hasEmpty).length)
const canImport = computed(() => previewRows.value.length > 0 && !importing.value)

// ── Drag & Drop ────────────────────────────────────────
function onDragEnter(e: DragEvent) {
  e.preventDefault()
  isDragging.value = true
}
function onDragLeave(e: DragEvent) {
  e.preventDefault()
  isDragging.value = false
}
function onDragOver(e: DragEvent) {
  e.preventDefault()
}
function onDrop(e: DragEvent) {
  e.preventDefault()
  isDragging.value = false
  const dropped = e.dataTransfer?.files?.[0]
  if (dropped && dropped.name.endsWith('.xlsx')) {
    processFile(dropped)
  } else {
    parseErrors.value = ['Solo se aceptan archivos .xlsx']
  }
}
function onFileSelect(e: Event) {
  const input = e.target as HTMLInputElement
  const selected = input.files?.[0]
  if (selected) processFile(selected)
  input.value = ''
}

// ── Parse Excel locally ────────────────────────────────
async function processFile(f: File) {
  file.value = f
  fileName.value = f.name
  previewRows.value = []
  parseErrors.value = []
  importResult.value = null
  importError.value = ''

  try {
    const buffer = await f.arrayBuffer()
    const wb = XLSX.read(buffer, { type: 'array' })
    const ws = wb.Sheets[wb.SheetNames[0]]
    const raw: unknown[][] = XLSX.utils.sheet_to_json(ws, { header: 1, defval: '' })

    if (raw.length < 2) {
      parseErrors.value = ['El archivo está vacío o no tiene filas de datos.']
      step.value = 'upload'
      return
    }

    // Validate headers
    const headers = (raw[0] as string[]).map(h => String(h).trim().toLowerCase().replace(/\s+/g, '_'))
    const missingHeaders = EXPECTED_HEADERS.filter(eh => !headers.includes(eh))
    if (missingHeaders.length > 0) {
      parseErrors.value = [`Encabezados faltantes: ${missingHeaders.join(', ')}. Descarga la plantilla para ver el formato correcto.`]
      step.value = 'upload'
      return
    }

    const rows: PreviewRow[] = []
    const errors: string[] = []

    for (let i = 1; i < raw.length; i++) {
      const r = raw[i] as (string | number)[]
      if (!r || r.every(c => c === '' || c === null || c === undefined)) continue

      try {
        const fiscalYear = Number(r[0]) || 0
        const accountCode = String(r[1] ?? '').trim()
        const departmentCode = String(r[2] ?? '').trim()
        const costCenterCode = String(r[3] ?? '').trim()
        const annualBudget = Number(r[4]) || 0
        const months: number[] = []
        for (let m = 0; m < 12; m++) {
          months.push(Number(r[5 + m]) || 0)
        }

        const monthlySum = months.reduce((s, v) => s + v, 0)
        const sumOk = Math.abs(monthlySum - annualBudget) < 0.01
        const hasEmpty = !fiscalYear || !accountCode || !departmentCode || !costCenterCode

        rows.push({
          rowNumber: i + 1,
          fiscalYear,
          accountCode,
          departmentCode,
          costCenterCode,
          annualBudget,
          months,
          sumOk,
          hasEmpty,
        })
      } catch {
        errors.push(`Fila ${i + 1}: error al parsear datos.`)
      }
    }

    previewRows.value = rows
    parseErrors.value = errors
    step.value = 'preview'
  } catch {
    parseErrors.value = ['No se pudo leer el archivo. Asegúrate de que es un archivo .xlsx válido.']
    step.value = 'upload'
  }
}

// ── Import to backend ──────────────────────────────────
async function doImport() {
  if (!file.value) return
  importing.value = true
  importError.value = ''

  try {
    const result = await budgetService.importBudgets(file.value, currentUser.value)
    importResult.value = result as ImportResult
    step.value = 'result'
  } catch (err: unknown) {
    const axiosErr = err as { response?: { data?: { mensaje?: string } }; message?: string }
    importError.value = axiosErr.response?.data?.mensaje || axiosErr.message || 'Error desconocido al importar.'
  } finally {
    importing.value = false
  }
}

// ── Download template ──────────────────────────────────
function downloadTemplate() {
  const headers = [
    'ejercicio', 'cuenta', 'departamento', 'centro_costo', 'presupuesto_anual',
    'ene', 'feb', 'mar', 'abr', 'may', 'jun', 'jul', 'ago', 'sep', 'oct', 'nov', 'dic',
  ]
  const example = [2025, 'CTA-001', 'DEP-001', 'CC-001', 120000, 10000, 10000, 10000, 10000, 10000, 10000, 10000, 10000, 10000, 10000, 10000, 10000]

  const wb = XLSX.utils.book_new()
  const ws = XLSX.utils.aoa_to_sheet([headers, example])

  // Set column widths
  ws['!cols'] = headers.map((h) => ({ wch: Math.max(h.length + 2, 14) }))

  XLSX.utils.book_append_sheet(wb, ws, 'Presupuestos')
  XLSX.writeFile(wb, 'plantilla_presupuesto.xlsx')
}

// ── Reset ──────────────────────────────────────────────
function reset() {
  file.value = null
  fileName.value = ''
  previewRows.value = []
  parseErrors.value = []
  importResult.value = null
  importError.value = ''
  step.value = 'upload'
}

// Format number as currency
function fmt(n: number): string {
  return n.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
}
</script>

<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex items-center justify-between">
      <div>
        <h2 class="text-2xl font-bold text-white">Importar Excel</h2>
        <p class="mt-1 text-sm text-slate-400">
          Carga masiva de presupuestos desde archivos .xlsx
        </p>
      </div>
      <button
        @click="downloadTemplate"
        class="group flex items-center gap-2 rounded-xl border border-slate-700/50 bg-slate-800/60 px-4 py-2.5 text-sm font-medium text-slate-300 transition-all duration-200 hover:border-brand-500/40 hover:bg-brand-600/10 hover:text-white"
      >
        <svg class="h-4 w-4 text-slate-500 transition-colors group-hover:text-brand-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
          <path stroke-linecap="round" stroke-linejoin="round" d="M3 16.5v2.25A2.25 2.25 0 005.25 21h13.5A2.25 2.25 0 0021 18.75V16.5M16.5 12L12 16.5m0 0L7.5 12m4.5 4.5V3" />
        </svg>
        Descargar plantilla
      </button>
    </div>

    <!-- Step Indicators -->
    <div class="flex items-center gap-2">
      <div
        v-for="(s, i) in [
          { key: 'upload', label: 'Seleccionar archivo' },
          { key: 'preview', label: 'Revisar datos' },
          { key: 'result', label: 'Resultados' },
        ]"
        :key="s.key"
        class="flex items-center gap-2"
      >
        <div
          :class="[
            'flex h-7 w-7 items-center justify-center rounded-full text-xs font-bold transition-all duration-300',
            step === s.key
              ? 'bg-brand-600 text-white shadow-lg shadow-brand-500/30'
              : (
                  (s.key === 'upload' && (step === 'preview' || step === 'result')) ||
                  (s.key === 'preview' && step === 'result')
                )
                ? 'bg-emerald-600/20 text-emerald-400'
                : 'bg-slate-800 text-slate-500',
          ]"
        >
          <template v-if="(s.key === 'upload' && (step === 'preview' || step === 'result')) || (s.key === 'preview' && step === 'result')">
            <svg class="h-3.5 w-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="3">
              <path stroke-linecap="round" stroke-linejoin="round" d="M4.5 12.75l6 6 9-13.5" />
            </svg>
          </template>
          <template v-else>{{ i + 1 }}</template>
        </div>
        <span
          :class="[
            'text-xs font-medium transition-colors',
            step === s.key ? 'text-white' : 'text-slate-500',
          ]"
        >{{ s.label }}</span>
        <svg v-if="i < 2" class="mx-1 h-4 w-4 text-slate-700" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
          <path stroke-linecap="round" stroke-linejoin="round" d="M8.25 4.5l7.5 7.5-7.5 7.5" />
        </svg>
      </div>
    </div>

    <!-- ════════════ STEP 1: Upload ════════════ -->
    <div v-if="step === 'upload'" class="space-y-4">
      <!-- Drop Zone -->
      <div
        @dragenter="onDragEnter"
        @dragleave="onDragLeave"
        @dragover="onDragOver"
        @drop="onDrop"
        :class="[
          'relative flex min-h-[280px] cursor-pointer flex-col items-center justify-center rounded-2xl border-2 border-dashed transition-all duration-300',
          isDragging
            ? 'border-brand-400 bg-brand-600/10 shadow-xl shadow-brand-500/10'
            : 'border-slate-700/60 bg-slate-900/30 hover:border-slate-600 hover:bg-slate-800/30',
        ]"
        @click="($refs.fileInput as HTMLInputElement)?.click()"
      >
        <!-- Animated icon -->
        <div
          :class="[
            'mb-5 flex h-20 w-20 items-center justify-center rounded-2xl transition-all duration-300',
            isDragging
              ? 'bg-brand-600/20 text-brand-400 scale-110'
              : 'bg-slate-800/60 text-slate-500',
          ]"
        >
          <svg class="h-10 w-10" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5">
            <path stroke-linecap="round" stroke-linejoin="round" d="M19.5 14.25v-2.625a3.375 3.375 0 00-3.375-3.375h-1.5A1.125 1.125 0 0113.5 7.125v-1.5a3.375 3.375 0 00-3.375-3.375H8.25m6.75 12l-3-3m0 0l-3 3m3-3v6m-1.5-15H5.625c-.621 0-1.125.504-1.125 1.125v17.25c0 .621.504 1.125 1.125 1.125h12.75c.621 0 1.125-.504 1.125-1.125V11.25a9 9 0 00-9-9z" />
          </svg>
        </div>

        <p class="mb-2 text-base font-semibold text-white">
          {{ isDragging ? 'Suelta el archivo aquí' : 'Arrastra tu archivo Excel aquí' }}
        </p>
        <p class="mb-4 text-sm text-slate-500">
          o haz clic para seleccionar un archivo
        </p>
        <div class="flex items-center gap-2 rounded-full bg-slate-800/80 px-4 py-1.5 text-xs text-slate-400">
          <svg class="h-3.5 w-3.5 text-emerald-500" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <path stroke-linecap="round" stroke-linejoin="round" d="M9 12.75L11.25 15 15 9.75M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
          </svg>
          Formato aceptado: .xlsx
        </div>

        <input
          ref="fileInput"
          type="file"
          accept=".xlsx"
          class="hidden"
          @change="onFileSelect"
        />
      </div>

      <!-- Parse Errors -->
      <div v-if="parseErrors.length > 0" class="rounded-xl border border-rose-500/30 bg-rose-500/5 p-4">
        <div class="flex items-center gap-2 mb-2">
          <svg class="h-5 w-5 text-rose-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <path stroke-linecap="round" stroke-linejoin="round" d="M12 9v3.75m9-.75a9 9 0 11-18 0 9 9 0 0118 0zm-9 3.75h.008v.008H12v-.008z" />
          </svg>
          <span class="text-sm font-semibold text-rose-400">Error al procesar el archivo</span>
        </div>
        <ul class="space-y-1">
          <li v-for="(err, i) in parseErrors" :key="i" class="text-sm text-rose-300/80">• {{ err }}</li>
        </ul>
      </div>
    </div>

    <!-- ════════════ STEP 2: Preview ════════════ -->
    <div v-if="step === 'preview'" class="space-y-4">
      <!-- File info + actions bar -->
      <div class="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-slate-800/60 bg-slate-900/40 p-4">
        <div class="flex items-center gap-3">
          <div class="flex h-10 w-10 items-center justify-center rounded-lg bg-emerald-600/15 text-emerald-400">
            <svg class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5">
              <path stroke-linecap="round" stroke-linejoin="round" d="M19.5 14.25v-2.625a3.375 3.375 0 00-3.375-3.375h-1.5A1.125 1.125 0 0113.5 7.125v-1.5a3.375 3.375 0 00-3.375-3.375H8.25m2.25 0H5.625c-.621 0-1.125.504-1.125 1.125v17.25c0 .621.504 1.125 1.125 1.125h12.75c.621 0 1.125-.504 1.125-1.125V11.25a9 9 0 00-9-9z" />
            </svg>
          </div>
          <div>
            <p class="text-sm font-medium text-white">{{ fileName }}</p>
            <p class="text-xs text-slate-500">{{ previewRows.length }} fila{{ previewRows.length !== 1 ? 's' : '' }} encontrada{{ previewRows.length !== 1 ? 's' : '' }}</p>
          </div>
        </div>

        <div class="flex items-center gap-3">
          <!-- Validation summary pills -->
          <div class="flex items-center gap-2">
            <span class="flex items-center gap-1 rounded-full bg-emerald-500/10 px-3 py-1 text-xs font-medium text-emerald-400 ring-1 ring-emerald-500/20">
              <svg class="h-3 w-3" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="3">
                <path stroke-linecap="round" stroke-linejoin="round" d="M4.5 12.75l6 6 9-13.5" />
              </svg>
              {{ totalValid }} válidas
            </span>
            <span v-if="totalInvalid > 0" class="flex items-center gap-1 rounded-full bg-rose-500/10 px-3 py-1 text-xs font-medium text-rose-400 ring-1 ring-rose-500/20">
              <svg class="h-3 w-3" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="3">
                <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12" />
              </svg>
              {{ totalInvalid }} con problemas
            </span>
          </div>

          <button
            @click="reset"
            class="rounded-lg border border-slate-700/50 px-3 py-2 text-xs font-medium text-slate-400 transition-colors hover:border-slate-600 hover:text-white"
          >
            Cambiar archivo
          </button>
          <button
            @click="doImport"
            :disabled="!canImport"
            class="flex items-center gap-2 rounded-lg bg-brand-600 px-5 py-2 text-sm font-semibold text-white shadow-lg shadow-brand-600/20 transition-all hover:bg-brand-500 hover:shadow-brand-500/30 disabled:opacity-40 disabled:shadow-none"
          >
            <svg v-if="importing" class="h-4 w-4 animate-spin" fill="none" viewBox="0 0 24 24">
              <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4" />
              <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
            </svg>
            <svg v-else class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
              <path stroke-linecap="round" stroke-linejoin="round" d="M3 16.5v2.25A2.25 2.25 0 005.25 21h13.5A2.25 2.25 0 0021 18.75V16.5m-13.5-9L12 3m0 0l4.5 4.5M12 3v13.5" />
            </svg>
            {{ importing ? 'Importando...' : 'Importar al sistema' }}
          </button>
        </div>
      </div>

      <!-- Import Error -->
      <div v-if="importError" class="rounded-xl border border-rose-500/30 bg-rose-500/5 p-4">
        <div class="flex items-center gap-2">
          <svg class="h-5 w-5 text-rose-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <path stroke-linecap="round" stroke-linejoin="round" d="M12 9v3.75m9-.75a9 9 0 11-18 0 9 9 0 0118 0zm-9 3.75h.008v.008H12v-.008z" />
          </svg>
          <span class="text-sm font-semibold text-rose-400">Error al importar</span>
        </div>
        <p class="mt-1 text-sm text-rose-300/80">{{ importError }}</p>
      </div>

      <!-- Data Table -->
      <div class="overflow-hidden rounded-2xl border border-slate-800/60 bg-slate-900/30">
        <div class="overflow-x-auto">
          <table class="w-full text-left text-xs">
            <thead>
              <tr class="border-b border-slate-800 bg-slate-800/30">
                <th class="sticky left-0 bg-slate-800/80 px-3 py-3 text-slate-400 font-semibold">#</th>
                <th class="px-3 py-3 text-slate-400 font-semibold">Estado</th>
                <th class="px-3 py-3 text-slate-400 font-semibold">Ejercicio</th>
                <th class="px-3 py-3 text-slate-400 font-semibold">Cuenta</th>
                <th class="px-3 py-3 text-slate-400 font-semibold">Departamento</th>
                <th class="px-3 py-3 text-slate-400 font-semibold">Centro Costo</th>
                <th class="px-3 py-3 text-right text-slate-400 font-semibold">Anual</th>
                <th v-for="m in MONTH_NAMES" :key="m" class="px-2 py-3 text-right text-slate-400 font-semibold">{{ m }}</th>
                <th class="px-3 py-3 text-right text-slate-400 font-semibold">Σ Meses</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-800/40">
              <tr
                v-for="row in previewRows"
                :key="row.rowNumber"
                :class="[
                  'transition-colors',
                  !row.sumOk || row.hasEmpty
                    ? 'bg-rose-500/5 hover:bg-rose-500/10'
                    : 'hover:bg-slate-800/30',
                ]"
              >
                <td class="sticky left-0 bg-slate-900/80 px-3 py-2.5 font-mono text-slate-500">{{ row.rowNumber }}</td>
                <td class="px-3 py-2.5">
                  <span v-if="row.sumOk && !row.hasEmpty" class="flex h-5 w-5 items-center justify-center rounded-full bg-emerald-500/15 text-emerald-400">
                    <svg class="h-3 w-3" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="3">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M4.5 12.75l6 6 9-13.5" />
                    </svg>
                  </span>
                  <span v-else class="relative group flex h-5 w-5 items-center justify-center rounded-full bg-rose-500/15 text-rose-400">
                    <svg class="h-3 w-3" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="3">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M12 9v3.75m-9.303 3.376c-.866 1.5.217 3.374 1.948 3.374h14.71c1.73 0 2.813-1.874 1.948-3.374L13.949 3.378c-.866-1.5-3.032-1.5-3.898 0L2.697 16.126z" />
                    </svg>
                    <!-- Tooltip -->
                    <span class="absolute bottom-full left-1/2 z-10 mb-2 hidden -translate-x-1/2 whitespace-nowrap rounded-lg bg-slate-700 px-3 py-1.5 text-xs text-white shadow-xl group-hover:block">
                      {{ row.hasEmpty ? 'Campos vacíos' : 'Suma mensual ≠ anual' }}
                    </span>
                  </span>
                </td>
                <td class="px-3 py-2.5 text-slate-200">{{ row.fiscalYear }}</td>
                <td :class="['px-3 py-2.5', !row.accountCode ? 'text-rose-400 italic' : 'text-slate-200']">
                  {{ row.accountCode || '(vacío)' }}
                </td>
                <td :class="['px-3 py-2.5', !row.departmentCode ? 'text-rose-400 italic' : 'text-slate-200']">
                  {{ row.departmentCode || '(vacío)' }}
                </td>
                <td :class="['px-3 py-2.5', !row.costCenterCode ? 'text-rose-400 italic' : 'text-slate-200']">
                  {{ row.costCenterCode || '(vacío)' }}
                </td>
                <td class="px-3 py-2.5 text-right font-mono text-slate-200">{{ fmt(row.annualBudget) }}</td>
                <td v-for="(v, mi) in row.months" :key="mi" class="px-2 py-2.5 text-right font-mono text-slate-400">
                  {{ fmt(v) }}
                </td>
                <td :class="[
                  'px-3 py-2.5 text-right font-mono font-semibold',
                  row.sumOk ? 'text-emerald-400' : 'text-rose-400',
                ]">
                  {{ fmt(row.months.reduce((s, v) => s + v, 0)) }}
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- Parse errors from local read -->
      <div v-if="parseErrors.length > 0" class="rounded-xl border border-amber-500/30 bg-amber-500/5 p-4">
        <div class="flex items-center gap-2 mb-2">
          <svg class="h-5 w-5 text-amber-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <path stroke-linecap="round" stroke-linejoin="round" d="M12 9v3.75m-9.303 3.376c-.866 1.5.217 3.374 1.948 3.374h14.71c1.73 0 2.813-1.874 1.948-3.374L13.949 3.378c-.866-1.5-3.032-1.5-3.898 0L2.697 16.126z" />
          </svg>
          <span class="text-sm font-semibold text-amber-400">Advertencias del parseo</span>
        </div>
        <ul class="space-y-1">
          <li v-for="(err, i) in parseErrors" :key="i" class="text-sm text-amber-300/80">• {{ err }}</li>
        </ul>
      </div>
    </div>

    <!-- ════════════ STEP 3: Results ════════════ -->
    <div v-if="step === 'result' && importResult" class="space-y-5">
      <!-- Summary Cards -->
      <div class="grid grid-cols-1 gap-4 sm:grid-cols-3">
        <div class="rounded-xl border border-slate-800/60 bg-slate-900/40 p-5">
          <div class="flex items-center gap-3">
            <div class="flex h-11 w-11 items-center justify-center rounded-xl bg-blue-600/15 text-blue-400">
              <svg class="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5">
                <path stroke-linecap="round" stroke-linejoin="round" d="M19.5 14.25v-2.625a3.375 3.375 0 00-3.375-3.375h-1.5A1.125 1.125 0 0113.5 7.125v-1.5a3.375 3.375 0 00-3.375-3.375H8.25m0 12.75h7.5m-7.5 3H12M10.5 2.25H5.625c-.621 0-1.125.504-1.125 1.125v17.25c0 .621.504 1.125 1.125 1.125h12.75c.621 0 1.125-.504 1.125-1.125V11.25a9 9 0 00-9-9z" />
              </svg>
            </div>
            <div>
              <p class="text-2xl font-bold text-white">{{ importResult.inserted + importResult.failed }}</p>
              <p class="text-xs text-slate-500">Filas procesadas</p>
            </div>
          </div>
        </div>

        <div class="rounded-xl border border-emerald-500/20 bg-emerald-500/5 p-5">
          <div class="flex items-center gap-3">
            <div class="flex h-11 w-11 items-center justify-center rounded-xl bg-emerald-600/15 text-emerald-400">
              <svg class="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5">
                <path stroke-linecap="round" stroke-linejoin="round" d="M9 12.75L11.25 15 15 9.75M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
              </svg>
            </div>
            <div>
              <p class="text-2xl font-bold text-emerald-400">{{ importResult.inserted }}</p>
              <p class="text-xs text-slate-500">Insertados correctamente</p>
            </div>
          </div>
        </div>

        <div :class="['rounded-xl border p-5', importResult.failed > 0 ? 'border-rose-500/20 bg-rose-500/5' : 'border-slate-800/60 bg-slate-900/40']">
          <div class="flex items-center gap-3">
            <div :class="['flex h-11 w-11 items-center justify-center rounded-xl', importResult.failed > 0 ? 'bg-rose-600/15 text-rose-400' : 'bg-slate-800/60 text-slate-500']">
              <svg class="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5">
                <path stroke-linecap="round" stroke-linejoin="round" d="M12 9v3.75m-9.303 3.376c-.866 1.5.217 3.374 1.948 3.374h14.71c1.73 0 2.813-1.874 1.948-3.374L13.949 3.378c-.866-1.5-3.032-1.5-3.898 0L2.697 16.126z" />
              </svg>
            </div>
            <div>
              <p :class="['text-2xl font-bold', importResult.failed > 0 ? 'text-rose-400' : 'text-slate-400']">{{ importResult.failed }}</p>
              <p class="text-xs text-slate-500">Fallidos</p>
            </div>
          </div>
        </div>
      </div>

      <!-- Format Errors -->
      <div v-if="importResult.formatErrors && importResult.formatErrors.length > 0" class="rounded-xl border border-amber-500/30 bg-amber-500/5 p-4">
        <div class="flex items-center gap-2 mb-2">
          <svg class="h-5 w-5 text-amber-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <path stroke-linecap="round" stroke-linejoin="round" d="M12 9v3.75m-9.303 3.376c-.866 1.5.217 3.374 1.948 3.374h14.71c1.73 0 2.813-1.874 1.948-3.374L13.949 3.378c-.866-1.5-3.032-1.5-3.898 0L2.697 16.126z" />
          </svg>
          <span class="text-sm font-semibold text-amber-400">Errores de formato</span>
        </div>
        <ul class="space-y-1">
          <li v-for="(err, i) in importResult.formatErrors" :key="i" class="text-sm text-amber-300/80">• {{ err }}</li>
        </ul>
      </div>

      <!-- Detail Table -->
      <div v-if="importResult.details && importResult.details.length > 0" class="overflow-hidden rounded-2xl border border-slate-800/60 bg-slate-900/30">
        <div class="border-b border-slate-800/60 px-5 py-3">
          <h3 class="text-sm font-semibold text-white">Detalle por fila</h3>
        </div>
        <div class="max-h-80 overflow-y-auto">
          <table class="w-full text-left text-sm">
            <thead>
              <tr class="border-b border-slate-800/40 text-slate-500">
                <th class="px-5 py-2.5 text-xs font-semibold">Fila</th>
                <th class="px-5 py-2.5 text-xs font-semibold">Resultado</th>
                <th class="px-5 py-2.5 text-xs font-semibold">Detalle</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-800/30">
              <tr v-for="d in importResult.details" :key="d.rowNumber" class="hover:bg-slate-800/20">
                <td class="px-5 py-2 font-mono text-slate-400">{{ d.rowNumber }}</td>
                <td class="px-5 py-2">
                  <span v-if="d.inserted" class="inline-flex items-center gap-1 rounded-full bg-emerald-500/10 px-2.5 py-0.5 text-xs font-medium text-emerald-400 ring-1 ring-emerald-500/20">
                    <svg class="h-3 w-3" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="3">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M4.5 12.75l6 6 9-13.5" />
                    </svg>
                    Insertado
                  </span>
                  <span v-else class="inline-flex items-center gap-1 rounded-full bg-rose-500/10 px-2.5 py-0.5 text-xs font-medium text-rose-400 ring-1 ring-rose-500/20">
                    <svg class="h-3 w-3" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="3">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12" />
                    </svg>
                    Error
                  </span>
                </td>
                <td class="px-5 py-2 text-sm text-slate-400">{{ d.error || '—' }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- Action buttons -->
      <div class="flex items-center gap-3">
        <button
          @click="reset"
          class="flex items-center gap-2 rounded-xl bg-brand-600 px-5 py-2.5 text-sm font-semibold text-white shadow-lg shadow-brand-600/20 transition-all hover:bg-brand-500 hover:shadow-brand-500/30"
        >
          <svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <path stroke-linecap="round" stroke-linejoin="round" d="M12 4.5v15m7.5-7.5h-15" />
          </svg>
          Importar otro archivo
        </button>
        <router-link
          to="/budgets"
          class="flex items-center gap-2 rounded-xl border border-slate-700/50 px-5 py-2.5 text-sm font-medium text-slate-300 transition-all hover:border-slate-600 hover:text-white"
        >
          Ver Presupuestos
          <svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
            <path stroke-linecap="round" stroke-linejoin="round" d="M13.5 4.5L21 12m0 0l-7.5 7.5M21 12H3" />
          </svg>
        </router-link>
      </div>
    </div>
  </div>
</template>
