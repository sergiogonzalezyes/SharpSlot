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
    { title: 'Home', icon: 'mdi-home', to: { name: 'home' } },
    { title: 'Services', icon: 'mdi-scissors-cutting', to: { name: 'services' }, auth: true },
    { title: 'Schedule', icon: 'mdi-calendar', to: { name: 'schedule' }, auth: true },
    { title: 'Notifications', icon: 'mdi-bell', to: { name: 'notifications' }, auth: true },
    { title: 'Reviews', icon: 'mdi-star', to: { name: 'reviews' }, auth: true },
    { title: 'Barbers', icon: 'mdi-account-group', to: { name: 'barbers' }, roles: ['admin'] },
    { title: 'About', icon: 'mdi-information', to: { name: 'about' } },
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
    <v-app-bar elevation="2" color="primary">
      <v-app-bar-nav-icon @click="drawer = !drawer" />
      <v-toolbar-title class="font-weight-bold text-secondary">SharpSlot</v-toolbar-title>
      <v-spacer />
      <v-btn :icon="isDark ? 'mdi-weather-sunny' : 'mdi-weather-night'" @click="toggleTheme" />
      <template v-if="auth.isLoggedIn">
        <v-btn icon="mdi-account-circle" :to="{ name: 'profile' }" />
        <v-btn icon="mdi-logout" @click="logout" />
      </template>
      <template v-else>
        <v-btn variant="text" :to="{ name: 'login' }">Login</v-btn>
        <v-btn variant="outlined" color="secondary" :to="{ name: 'register' }">Register</v-btn>
      </template>
    </v-app-bar>

    <v-navigation-drawer v-model="drawer" temporary>
      <v-list nav>
        <v-list-item
          v-for="item in navItems"
          :key="item.title"
          :prepend-icon="item.icon"
          :title="item.title"
          :to="item.to"
          rounded="lg"
          @click="drawer = false"
        />
      </v-list>
    </v-navigation-drawer>

    <v-main>
      <router-view />
    </v-main>
  </v-app>
</template>
