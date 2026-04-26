import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import api from '@/lib/api'

export interface User {
  id: number
  username: string
  role: 'admin' | 'barber' | 'customer'
  firstName: string
  lastName: string
  email: string
  phoneNumber: string
}

const SESSION_KEY = 'sharpslot_user'
const TOKEN_KEY = 'sharpslot_token'
const AUTO_LOGOUT_MS = 10 * 60 * 1000

export const useAuthStore = defineStore('auth', () => {
  const user = ref<User | null>(JSON.parse(localStorage.getItem(SESSION_KEY) ?? 'null'))
  let logoutTimer: ReturnType<typeof setTimeout> | null = null

  const isLoggedIn  = computed(() => !!user.value)
  const isAdmin     = computed(() => user.value?.role === 'admin')
  const isBarber    = computed(() => user.value?.role === 'barber')
  const isCustomer  = computed(() => user.value?.role === 'customer')
  const isStaff     = computed(() => user.value?.role === 'admin' || user.value?.role === 'barber')

  function persist(u: User) {
    user.value = u
    localStorage.setItem(SESSION_KEY, JSON.stringify(u))
  }

  function startLogoutTimer() {
    if (logoutTimer) clearTimeout(logoutTimer)
    logoutTimer = setTimeout(() => logout(), AUTO_LOGOUT_MS)
  }

  async function login(username: string, password: string) {
    const { data } = await api.post('/login', { username, password })
    if (!data.success) throw new Error(data.message ?? 'Login failed')

    // Store JWT token so the axios interceptor picks it up
    if (data.token) localStorage.setItem(TOKEN_KEY, data.token)

    const u = data.user
    persist({
      id:          u.userId,
      username:    u.username,
      role:        u.role,
      firstName:   u.firstName,
      lastName:    u.lastName,
      email:       u.email,
      phoneNumber: u.phone,
    })
    startLogoutTimer()
    return user.value!
  }

  async function register(payload: {
    username: string
    password: string
    firstName: string
    lastName: string
    email: string
    phoneNumber: string
  }) {
    const { data } = await api.post('/register', payload)
    if (!data.success) throw new Error(data.message ?? 'Registration failed')
  }

  async function updateProfile(payload: Partial<Pick<User, 'firstName' | 'lastName' | 'email' | 'phoneNumber'>>) {
    const { data } = await api.put('/update-profile', {
      ...payload,
      username: user.value?.username,
    })
    if (!data.success) throw new Error(data.message ?? 'Update failed')
    const updated = data.user
    persist({
      ...user.value!,
      firstName:   updated.firstName,
      lastName:    updated.lastName,
      email:       updated.email,
      phoneNumber: updated.phoneNumber,
    })
  }

  function logout() {
    user.value = null
    localStorage.removeItem(SESSION_KEY)
    localStorage.removeItem(TOKEN_KEY)
    if (logoutTimer) clearTimeout(logoutTimer)
  }

  return { user, isLoggedIn, isAdmin, isBarber, isCustomer, isStaff, login, register, updateProfile, logout }
})
