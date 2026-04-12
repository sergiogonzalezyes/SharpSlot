<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/store/auth'

const router = useRouter()
const auth = useAuthStore()

const username = ref('')
const password = ref('')
const showPassword = ref(false)
const loading = ref(false)
const errorMsg = ref('')

async function submit() {
  errorMsg.value = ''
  loading.value = true
  try {
    const user = await auth.login(username.value, password.value)
    if (user.role === 'admin' || user.role === 'barber') {
      router.push({ name: 'schedule' })
    } else {
      router.push({ name: 'home' })
    }
  } catch (e: unknown) {
    errorMsg.value = e instanceof Error ? e.message : 'Invalid username or password'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <v-container class="fill-height" fluid>
    <v-row align="center" justify="center">
      <v-col cols="12" sm="8" md="4">
        <v-card elevation="4" rounded="lg">
          <v-card-title class="text-h5 font-weight-bold text-center pt-6 pb-2">
            Welcome Back
          </v-card-title>
          <v-card-subtitle class="text-center pb-4">Sign in to SharpSlot</v-card-subtitle>

          <v-card-text>
            <v-alert v-if="errorMsg" type="error" variant="tonal" class="mb-4" density="compact">
              {{ errorMsg }}
            </v-alert>

            <v-form @submit.prevent="submit">
              <v-text-field
                v-model="username"
                label="Username"
                prepend-inner-icon="mdi-account"
                variant="outlined"
                class="mb-3"
                required
                autofocus
              />
              <v-text-field
                v-model="password"
                label="Password"
                prepend-inner-icon="mdi-lock"
                :type="showPassword ? 'text' : 'password'"
                :append-inner-icon="showPassword ? 'mdi-eye-off' : 'mdi-eye'"
                @click:append-inner="showPassword = !showPassword"
                variant="outlined"
                class="mb-1"
                required
              />

              <v-btn
                type="submit"
                color="primary"
                size="large"
                block
                :loading="loading"
                class="mt-4"
              >
                Sign In
              </v-btn>
            </v-form>
          </v-card-text>

          <v-card-text class="text-center pt-0 pb-6">
            Don't have an account?
            <router-link :to="{ name: 'register' }" class="text-primary font-weight-medium">
              Register here
            </router-link>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>
