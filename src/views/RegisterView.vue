<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/store/auth'

const router = useRouter()
const auth = useAuthStore()

const form = ref({ username: '', password: '', firstName: '', lastName: '', email: '', phoneNumber: '' })
const showPassword = ref(false)
const loading = ref(false)
const errorMsg = ref('')

async function submit() {
  errorMsg.value = ''
  loading.value = true
  try {
    await auth.register(form.value)
    router.push({ name: 'login' })
  } catch (e: unknown) {
    errorMsg.value = e instanceof Error ? e.message : 'Registration failed. Please try again.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <v-container class="fill-height" fluid>
    <v-row align="center" justify="center" class="py-8">
      <v-col cols="12" sm="8" md="5">
        <v-card elevation="4" rounded="lg">
          <v-card-title class="text-h5 font-weight-bold text-center pt-6 pb-2">Create Account</v-card-title>
          <v-card-subtitle class="text-center pb-4">Join SharpSlot today</v-card-subtitle>

          <v-card-text>
            <v-alert v-if="errorMsg" type="error" variant="tonal" class="mb-4" density="compact">
              {{ errorMsg }}
            </v-alert>
            <v-form @submit.prevent="submit">
              <v-row>
                <v-col cols="6">
                  <v-text-field v-model="form.firstName" label="First Name" variant="outlined" required />
                </v-col>
                <v-col cols="6">
                  <v-text-field v-model="form.lastName" label="Last Name" variant="outlined" required />
                </v-col>
              </v-row>
              <v-text-field v-model="form.username" label="Username" prepend-inner-icon="mdi-account" variant="outlined" class="mb-3" required />
              <v-text-field v-model="form.email" label="Email" type="email" prepend-inner-icon="mdi-email" variant="outlined" class="mb-3" required />
              <v-text-field v-model="form.phoneNumber" label="Phone Number" prepend-inner-icon="mdi-phone" variant="outlined" class="mb-3" required />
              <v-text-field
                v-model="form.password"
                label="Password"
                prepend-inner-icon="mdi-lock"
                :type="showPassword ? 'text' : 'password'"
                :append-inner-icon="showPassword ? 'mdi-eye-off' : 'mdi-eye'"
                @click:append-inner="showPassword = !showPassword"
                variant="outlined"
                required
              />
              <v-btn type="submit" color="primary" size="large" block :loading="loading" class="mt-4">
                Create Account
              </v-btn>
            </v-form>
          </v-card-text>

          <v-card-text class="text-center pt-0 pb-6">
            Already have an account?
            <router-link :to="{ name: 'login' }" class="text-primary font-weight-medium">Sign in</router-link>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>
