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
const AUTO_LOGOUT_MS = 10 * 60 * 1000

export const useAuthStore = defineStore('auth', () => {
  const user = ref<User | null>(JSON.parse(localStorage.getItem(SESSION_KEY) ?? 'null'))
  let logoutTimer: ReturnType<typeof setTimeout> | null = null

  const isLoggedIn = computed(() => !!user.value)
  const isAdmin = computed(() => user.value?.role === 'admin')
  const isBarber = computed(() => user.value?.role === 'barber')
  const isCustomer = computed(() => user.value?.role === 'customer')
  const isStaff = computed(() => user.value?.role === 'admin' || user.value?.role === 'barber')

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
    const u = data.user
    persist({
      id: u.user_id,
      username: u.username,
      role: u.role,
      firstName: u.first_name,
      lastName: u.last_name,
      email: u.email,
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
    const { data } = await api.post('/register', {
      username: payload.username,
      password: payload.password,
      firstName: payload.firstName,
      lastName: payload.lastName,
      email: payload.email,
      phoneNumber: payload.phoneNumber,
    })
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
      firstName: updated.firstName,
      lastName: updated.lastName,
      email: updated.email,
      phoneNumber: updated.phoneNumber,
    })
  }

  function logout() {
    user.value = null
    localStorage.removeItem(SESSION_KEY)
    if (logoutTimer) clearTimeout(logoutTimer)
  }

  return {
    user,
    isLoggedIn,
    isAdmin,
    isBarber,
    isCustomer,
    isStaff,
    login,
    register,
    updateProfile,
    logout,
  }
})
