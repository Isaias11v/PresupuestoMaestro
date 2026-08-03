<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import AppLayout from './layouts/AppLayout.vue'

const route = useRoute()
const isLoginPage = computed(() => route.name === 'Login')
</script>

<template>
  <!-- Login has its own full-screen layout -->
  <router-view v-if="isLoginPage" />
  <!-- All other pages use the AppLayout with sidebar -->
  <AppLayout v-else />
</template>
