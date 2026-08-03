<script setup lang="ts">
defineProps<{
  title: string
  value: string | number
  subtitle?: string
  color: 'indigo' | 'emerald' | 'amber' | 'rose' | 'sky'
  icon: string
}>()

const colorMap: Record<string, { bg: string; text: string; ring: string; iconBg: string }> = {
  indigo: {
    bg: 'from-indigo-500/10 to-indigo-600/5',
    text: 'text-indigo-400',
    ring: 'ring-indigo-500/20',
    iconBg: 'from-indigo-500 to-indigo-700',
  },
  emerald: {
    bg: 'from-emerald-500/10 to-emerald-600/5',
    text: 'text-emerald-400',
    ring: 'ring-emerald-500/20',
    iconBg: 'from-emerald-500 to-emerald-700',
  },
  amber: {
    bg: 'from-amber-500/10 to-amber-600/5',
    text: 'text-amber-400',
    ring: 'ring-amber-500/20',
    iconBg: 'from-amber-500 to-amber-700',
  },
  rose: {
    bg: 'from-rose-500/10 to-rose-600/5',
    text: 'text-rose-400',
    ring: 'ring-rose-500/20',
    iconBg: 'from-rose-500 to-rose-700',
  },
  sky: {
    bg: 'from-sky-500/10 to-sky-600/5',
    text: 'text-sky-400',
    ring: 'ring-sky-500/20',
    iconBg: 'from-sky-500 to-sky-700',
  },
}
</script>

<template>
  <div
    :class="[
      'group relative overflow-hidden rounded-2xl border border-slate-800/50 bg-gradient-to-br p-5 ring-1 transition-all duration-300 hover:scale-[1.02] hover:shadow-lg',
      colorMap[color].bg,
      colorMap[color].ring,
    ]"
  >
    <!-- Glow decoration -->
    <div
      class="pointer-events-none absolute -right-8 -top-8 h-24 w-24 rounded-full bg-gradient-to-br opacity-20 blur-2xl transition-opacity group-hover:opacity-40"
      :class="colorMap[color].iconBg"
    />

    <div class="flex items-start justify-between">
      <div>
        <p class="text-xs font-semibold uppercase tracking-wider text-slate-400">
          {{ title }}
        </p>
        <p class="mt-2 text-3xl font-bold text-white">{{ value }}</p>
        <p v-if="subtitle" class="mt-1 text-sm" :class="colorMap[color].text">
          {{ subtitle }}
        </p>
      </div>
      <div
        :class="[
          'flex h-11 w-11 items-center justify-center rounded-xl bg-gradient-to-br shadow-lg',
          colorMap[color].iconBg,
        ]"
      >
        <svg
          class="h-5 w-5 text-white"
          fill="none"
          viewBox="0 0 24 24"
          stroke="currentColor"
          stroke-width="2"
          v-html="icon"
        />
      </div>
    </div>
  </div>
</template>
