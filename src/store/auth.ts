import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import api from '@/lib/api'

interface User {
  id: number
  name: string
  email: string
  role: 'admin' | 'barber' | 'customer'
}

const SESSION_KEY = 'sharpslot_user'
const AUTO_LOGOUT_MS = 10 * 60 * 1000 // 10 minutes

export const useAuthStore = defineStore('auth', () => {
  const user = ref<User | null>(JSON.parse(localStorage.getItem(SESSION_KEY) ?? 'null'))
  const token = ref<string | null>(localStorage.getItem('sharpslot_token'))
  let logoutTimer: ReturnType<typeof setTimeout> | null = null

  const isLoggedIn = computed(() => !!user.value)
  const isAdmin = computed(() => user.value?.role === 'admin')
  const isBarber = computed(() => user.value?.role === 'barber')
  const isCustomer = computed(() => user.value?.role === 'customer')

  function startLogoutTimer() {
    if (logoutTimer) clearTimeout(logoutTimer)
    logoutTimer = setTimeout(() => logout(), AUTO_LOGOUT_MS)
  }

  async function login(email: string, password: string) {
    const { data } = await api.post('/login', { email, password })
    user.value = data.user
    token.value = data.token
    localStorage.setItem(SESSION_KEY, JSON.stringify(data.user))
    localStorage.setItem('sharpslot_token', data.token)
    startLogoutTimer()
  }

  async function register(payload: { name: string; email: string; password: string; role: string }) {
    const { data } = await api.post('/register', payload)
    user.value = data.user
    token.value = data.token
    localStorage.setItem(SESSION_KEY, JSON.stringify(data.user))
    localStorage.setItem('sharpslot_token', data.token)
    startLogoutTimer()
  }

  function logout() {
    user.value = null
    token.value = null
    localStorage.removeItem(SESSION_KEY)
    localStorage.removeItem('sharpslot_token')
    if (logoutTimer) clearTimeout(logoutTimer)
  }

  async function updateProfile(payload: Partial<User>) {
    const { data } = await api.put(`/users/${user.value?.id}`, payload)
    user.value = { ...user.value!, ...data }
    localStorage.setItem(SESSION_KEY, JSON.stringify(user.value))
  }

  return { user, token, isLoggedIn, isAdmin, isBarber, isCustomer, login, register, logout, updateProfile }
})
