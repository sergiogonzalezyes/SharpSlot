<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/store/auth'
import { useTheme } from 'vuetify'

const router = useRouter()
const auth = useAuthStore()
const theme = useTheme()

const drawer = ref(false)
const isDark = ref(false)

function toggleTheme() {
  isDark.value = !isDark.value
  theme.global.name.value = isDark.value ? 'dark' : 'light'
}

function logout() {
  auth.logout()
  router.push({ name: 'login' })
}

const navItems = computed(() => {
  const items = [
    { title: 'Home',          icon: 'mdi-home',          to: { name: 'home' } },
    { title: 'Services',      icon: 'mdi-scissors-cutting', to: { name: 'services' },      auth: true },
    { title: 'Schedule',      icon: 'mdi-calendar',      to: { name: 'schedule' },      auth: true },
    { title: 'Notifications', icon: 'mdi-bell',          to: { name: 'notifications' }, auth: true },
    { title: 'Reviews',       icon: 'mdi-star',          to: { name: 'reviews' },       auth: true },
    { title: 'Barbers',       icon: 'mdi-account-group', to: { name: 'barbers' },       roles: ['admin'] },
    { title: 'About',         icon: 'mdi-information',   to: { name: 'about' } },
  ]
  return items.filter((item) => {
    if (item.roles) return auth.isLoggedIn && item.roles.includes(auth.user?.role ?? '')
    if (item.auth) return auth.isLoggedIn
    return true
  })
})
</script>

<template>
  <v-app>
    <v-app-bar elevation="0" color="primary" class="app-bar-border">
      <v-app-bar-nav-icon @click="drawer = !drawer" />

      <v-toolbar-title class="brand-title" @click="router.push({ name: 'home' })">
        Sharp<span class="brand-accent">Slot</span>
      </v-toolbar-title>

      <v-spacer />

      <v-btn
        :icon="isDark ? 'mdi-weather-sunny' : 'mdi-weather-night'"
        variant="text"
        @click="toggleTheme"
      />

      <template v-if="auth.isLoggedIn">
        <v-btn icon="mdi-account-circle" variant="text" :to="{ name: 'profile' }" />
        <v-btn icon="mdi-logout" variant="text" @click="logout" />
      </template>
      <template v-else>
        <v-btn variant="text" class="text-white" :to="{ name: 'login' }">Login</v-btn>
        <v-btn variant="outlined" color="secondary" rounded="pill" class="ml-1 mr-2" :to="{ name: 'register' }">
          Register
        </v-btn>
      </template>
    </v-app-bar>

    <v-navigation-drawer v-model="drawer" temporary>
      <!-- Drawer brand header -->
      <div class="drawer-header">
        <span class="drawer-brand">Sharp<span class="drawer-brand-accent">Slot</span></span>
      </div>

      <v-divider />

      <v-list nav class="pt-2">
        <v-list-item
          v-for="item in navItems"
          :key="item.title"
          :prepend-icon="item.icon"
          :title="item.title"
          :to="item.to"
          rounded="lg"
          class="mb-1"
          @click="drawer = false"
        />
      </v-list>
    </v-navigation-drawer>

    <v-main>
      <router-view />
    </v-main>
  </v-app>
</template>

<style scoped>
.app-bar-border {
  border-bottom: 1px solid rgba(143, 175, 159, 0.2) !important;
}

.brand-title {
  cursor: pointer;
  font-weight: 700;
  font-size: 1.25rem;
  letter-spacing: -0.02em;
  color: #ffffff !important;
  user-select: none;
}

.brand-accent {
  color: #8FAF9F;
}

.drawer-header {
  display: flex;
  align-items: center;
  padding: 20px 16px 16px;
}

.drawer-brand {
  font-size: 1.2rem;
  font-weight: 700;
  letter-spacing: -0.02em;
  color: #232B28;
}

.drawer-brand-accent {
  color: #5C7A6E;
}
</style>
