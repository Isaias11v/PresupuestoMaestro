<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import SidebarNav from '../components/SidebarNav.vue'
import { useAuthStore } from '../stores/authStore'

const sidebarCollapsed = ref(false)
const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const showUserMenu = ref(false)

const pageTitle = computed(() => (route.meta.title as string) || 'Panel de Control')

function handleLogout() {
  auth.logout()
  router.push('/login')
}
</script>

<template>
  <div class="flex h-screen overflow-hidden bg-slate-950">
    <!-- Sidebar -->
    <SidebarNav
      :collapsed="sidebarCollapsed"
      @toggle="sidebarCollapsed = !sidebarCollapsed"
    />

    <!-- Main Content -->
    <div class="flex flex-1 flex-col overflow-hidden">
      <!-- Top Header Bar -->
      <header
        class="flex h-16 shrink-0 items-center justify-between border-b border-slate-800/60 bg-slate-950/80 px-6 backdrop-blur-sm"
      >
        <div class="flex items-center gap-3">
          <button
            @click="sidebarCollapsed = !sidebarCollapsed"
            class="rounded-lg p-2 text-slate-400 transition-colors hover:bg-slate-800 hover:text-white lg:hidden"
          >
            <svg class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
              <path stroke-linecap="round" stroke-linejoin="round" d="M3.75 6.75h16.5M3.75 12h16.5m-16.5 5.25h16.5" />
            </svg>
          </button>
          <h1 class="text-lg font-semibold text-white">{{ pageTitle }}</h1>
        </div>

        <div class="flex items-center gap-3">
          <!-- Role badge -->
          <span
            v-if="auth.currentUser"
            :class="[
              'hidden rounded-full px-2.5 py-0.5 text-[10px] font-semibold uppercase tracking-wider ring-1 sm:inline-flex',
              auth.isAdmin
                ? 'bg-amber-500/10 text-amber-400 ring-amber-500/20'
                : 'bg-sky-500/10 text-sky-400 ring-sky-500/20',
            ]"
          >
            {{ auth.isAdmin ? 'Admin' : 'Usuario' }}
          </span>

          <!-- Notification bell -->
          <button class="relative rounded-lg p-2 text-slate-400 transition-colors hover:bg-slate-800 hover:text-white">
            <svg class="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
              <path stroke-linecap="round" stroke-linejoin="round" d="M14.857 17.082a23.848 23.848 0 005.454-1.31A8.967 8.967 0 0118 9.75v-.7V9A6 6 0 006 9v.75a8.967 8.967 0 01-2.312 6.022c1.733.64 3.56 1.085 5.455 1.31m5.714 0a24.255 24.255 0 01-5.714 0m5.714 0a3 3 0 11-5.714 0" />
            </svg>
            <span class="absolute right-1.5 top-1.5 h-2 w-2 rounded-full bg-brand-500 ring-2 ring-slate-950"></span>
          </button>

          <!-- User dropdown -->
          <div class="relative">
            <button
              @click="showUserMenu = !showUserMenu"
              class="flex items-center gap-2 rounded-lg border border-slate-800 px-3 py-1.5 transition-colors hover:border-slate-700 hover:bg-slate-800/50"
            >
              <div
                :class="[
                  'flex h-7 w-7 items-center justify-center rounded-full text-xs font-bold text-white',
                  auth.isAdmin
                    ? 'bg-gradient-to-br from-amber-500 to-amber-700'
                    : 'bg-gradient-to-br from-brand-500 to-brand-700',
                ]"
              >
                {{ auth.currentUser?.initials || '?' }}
              </div>
              <span class="hidden text-sm font-medium text-slate-300 sm:block">
                {{ auth.currentUser?.displayName || 'Usuario' }}
              </span>
              <svg class="hidden h-4 w-4 text-slate-500 sm:block" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                <path stroke-linecap="round" stroke-linejoin="round" d="M19.5 8.25l-7.5 7.5-7.5-7.5" />
              </svg>
            </button>

            <!-- Dropdown menu -->
            <transition name="fade">
              <div
                v-if="showUserMenu"
                class="absolute right-0 top-full z-50 mt-2 w-56 overflow-hidden rounded-xl border border-slate-700/50 bg-slate-900 shadow-2xl shadow-black/40"
              >
                <!-- User info -->
                <div class="border-b border-slate-800 px-4 py-3">
                  <p class="text-sm font-semibold text-white">{{ auth.currentUser?.displayName }}</p>
                  <p class="text-xs text-slate-500">@{{ auth.currentUser?.username }}</p>
                  <span
                    :class="[
                      'mt-1.5 inline-flex rounded-full px-2 py-0.5 text-[10px] font-semibold uppercase tracking-wider ring-1',
                      auth.isAdmin
                        ? 'bg-amber-500/10 text-amber-400 ring-amber-500/20'
                        : 'bg-sky-500/10 text-sky-400 ring-sky-500/20',
                    ]"
                  >
                    {{ auth.isAdmin ? 'Administrador' : 'Usuario estándar' }}
                  </span>
                </div>

                <!-- Logout -->
                <div class="p-1.5">
                  <button
                    @click="handleLogout"
                    class="flex w-full items-center gap-2.5 rounded-lg px-3 py-2 text-sm text-slate-400 transition-colors hover:bg-rose-600/10 hover:text-rose-400"
                  >
                    <svg class="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M15.75 9V5.25A2.25 2.25 0 0013.5 3h-6a2.25 2.25 0 00-2.25 2.25v13.5A2.25 2.25 0 007.5 21h6a2.25 2.25 0 002.25-2.25V15m3 0l3-3m0 0l-3-3m3 3H9" />
                    </svg>
                    Cerrar Sesión
                  </button>
                </div>
              </div>
            </transition>

            <!-- Click outside to close -->
            <div v-if="showUserMenu" class="fixed inset-0 z-40" @click="showUserMenu = false" />
          </div>
        </div>
      </header>

      <!-- Page Content -->
      <main class="flex-1 overflow-auto p-6">
        <router-view v-slot="{ Component }">
          <transition name="slide" mode="out-in">
            <component :is="Component" />
          </transition>
        </router-view>
      </main>
    </div>
  </div>
</template>
