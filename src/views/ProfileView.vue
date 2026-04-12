<script setup lang="ts">
import { ref, reactive, watch } from 'vue'
import { useAuthStore } from '@/store/auth'

const auth = useAuthStore()
const editing = ref(false)
const loading = ref(false)
const successMsg = ref('')
const errorMsg = ref('')

const form = reactive({
  firstName: auth.user?.firstName ?? '',
  lastName: auth.user?.lastName ?? '',
  email: auth.user?.email ?? '',
  phoneNumber: auth.user?.phoneNumber ?? '',
})

watch(() => auth.user, (u) => {
  if (u) Object.assign(form, { firstName: u.firstName, lastName: u.lastName, email: u.email, phoneNumber: u.phoneNumber })
})

async function save() {
  loading.value = true
  errorMsg.value = ''
  successMsg.value = ''
  try {
    await auth.updateProfile({ ...form })
    successMsg.value = 'Profile updated successfully.'
    editing.value = false
  } catch (e: unknown) {
    errorMsg.value = e instanceof Error ? e.message : 'Failed to update profile.'
  } finally {
    loading.value = false
  }
}

function cancel() {
  const u = auth.user
  if (u) Object.assign(form, { firstName: u.firstName, lastName: u.lastName, email: u.email, phoneNumber: u.phoneNumber })
  editing.value = false
}
</script>

<template>
  <v-container class="fill-height" fluid>
    <v-row align="center" justify="center">
      <v-col cols="12" sm="8" md="5">
        <v-card rounded="lg" elevation="4">
          <v-card-title class="text-h5 font-weight-bold text-center pt-6 pb-2">Your Profile</v-card-title>

          <v-card-text>
            <div class="d-flex justify-center mb-6">
              <v-avatar size="100" color="primary">
                <span class="text-h4 text-white">
                  {{ auth.user?.firstName?.charAt(0).toUpperCase() }}{{ auth.user?.lastName?.charAt(0).toUpperCase() }}
                </span>
              </v-avatar>
            </div>

            <v-chip :color="auth.user?.role === 'admin' ? 'error' : auth.user?.role === 'barber' ? 'warning' : 'success'" class="mb-6 d-flex justify-center" size="small">
              {{ auth.user?.role }}
            </v-chip>

            <v-alert v-if="successMsg" type="success" variant="tonal" density="compact" class="mb-4">{{ successMsg }}</v-alert>
            <v-alert v-if="errorMsg" type="error" variant="tonal" density="compact" class="mb-4">{{ errorMsg }}</v-alert>

            <v-row>
              <v-col cols="6">
                <v-text-field v-model="form.firstName" label="First Name" variant="outlined" :readonly="!editing" />
              </v-col>
              <v-col cols="6">
                <v-text-field v-model="form.lastName" label="Last Name" variant="outlined" :readonly="!editing" />
              </v-col>
            </v-row>
            <v-text-field v-model="form.email" label="Email" variant="outlined" :readonly="!editing" class="mb-3" />
            <v-text-field v-model="form.phoneNumber" label="Phone Number" variant="outlined" :readonly="!editing" />
          </v-card-text>

          <v-card-actions class="justify-center pb-6 ga-3">
            <template v-if="editing">
              <v-btn variant="text" @click="cancel">Cancel</v-btn>
              <v-btn color="primary" :loading="loading" @click="save">Save Changes</v-btn>
            </template>
            <v-btn v-else color="primary" variant="tonal" prepend-icon="mdi-pencil" @click="editing = true">
              Edit Profile
            </v-btn>
          </v-card-actions>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>
