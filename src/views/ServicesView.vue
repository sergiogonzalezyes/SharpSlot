<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useAuthStore } from '@/store/auth'
import api from '@/lib/api'
import AddServiceModal from '@/components/AddServiceModal.vue'
import EditServiceModal from '@/components/EditServiceModal.vue'
import BookingModal from '@/components/BookingModal.vue'
import AppFooter from '@/components/AppFooter.vue'

interface Service {
  Service_ID: number
  Service_Name: string
  Service_Description: string
  Service_Price: number
  Service_Duration: number
  image?: string
}

const auth = useAuthStore()
const services = ref<Service[]>([])
const loading = ref(false)
const errorMsg = ref('')

const showAddModal = ref(false)
const showEditModal = ref(false)
const showBookModal = ref(false)
const selectedService = ref<Service | null>(null)

async function fetchServices() {
  loading.value = true
  errorMsg.value = ''
  try {
    const endpoint = auth.isStaff
      ? `/services/${auth.user?.id}`
      : '/services'
    const { data } = await api.get(endpoint)
    services.value = (data.services as Service[]).map((s, i) => ({
      ...s,
      image: `sample${(i % 3) + 1}.png`,
    }))
  } catch (e: unknown) {
    errorMsg.value = e instanceof Error ? e.message : 'Failed to load services.'
  } finally {
    loading.value = false
  }
}

async function deleteService(id: number) {
  try {
    await api.delete(`/services/${id}/${auth.user?.id}`)
    services.value = services.value.filter(s => s.Service_ID !== id)
  } catch { /* silent */ }
}

async function disableService(id: number) {
  try {
    await api.put(`/services/disable/${id}/${auth.user?.id}`)
  } catch { /* silent */ }
}

function openEdit(service: Service) {
  selectedService.value = service
  showEditModal.value = true
}

function openBook(service: Service) {
  selectedService.value = service
  showBookModal.value = true
}

function onServiceUpdated(updated: Service) {
  const idx = services.value.findIndex(s => s.Service_ID === updated.Service_ID)
  if (idx !== -1) services.value[idx] = { ...services.value[idx], ...updated }
}

onMounted(fetchServices)
</script>

<template>
  <v-container class="py-6" style="max-width:1200px">
    <v-row align="center" class="mb-6">
      <v-col>
        <h1 class="text-h4 font-weight-bold">Services</h1>
      </v-col>
      <v-col cols="auto" v-if="auth.isAdmin">
        <v-btn color="primary" prepend-icon="mdi-plus" @click="showAddModal = true">
          Add Service
        </v-btn>
      </v-col>
    </v-row>

    <v-alert v-if="errorMsg" type="error" variant="tonal" class="mb-4">{{ errorMsg }}</v-alert>

    <v-row v-if="loading" justify="center" class="py-12">
      <v-progress-circular indeterminate color="primary" size="48" />
    </v-row>

    <v-row v-else>
      <v-col v-for="service in services" :key="service.Service_ID" cols="12" sm="6" md="4">
        <v-card rounded="lg" elevation="2" height="100%" class="d-flex flex-column">
          <v-img :src="`/${service.image}`" height="160" cover>
            <template #error>
              <v-sheet height="160" color="grey-lighten-3" class="d-flex align-center justify-center">
                <v-icon size="48" color="grey">mdi-scissors-cutting</v-icon>
              </v-sheet>
            </template>
          </v-img>

          <v-card-title class="text-center pb-1">{{ service.Service_Name }}</v-card-title>
          <v-card-text class="text-center flex-grow-1">
            <p class="text-body-2 text-medium-emphasis mb-2">{{ service.Service_Description }}</p>
            <p class="text-h6 font-weight-bold">${{ service.Service_Price }}</p>
            <p class="text-caption text-medium-emphasis">{{ service.Service_Duration }} min</p>
          </v-card-text>

          <v-card-actions class="justify-center pa-3 flex-wrap ga-2">
            <v-btn v-if="!auth.isStaff" color="primary" variant="tonal" @click="openBook(service)">
              Book Now
            </v-btn>
            <v-btn v-if="auth.isAdmin" color="secondary" variant="tonal" @click="openEdit(service)">
              Edit
            </v-btn>
            <v-btn v-if="auth.isStaff" color="warning" variant="tonal" @click="disableService(service.Service_ID)">
              Disable
            </v-btn>
            <v-btn v-if="auth.isAdmin" color="error" variant="tonal" @click="deleteService(service.Service_ID)">
              Remove
            </v-btn>
          </v-card-actions>
        </v-card>
      </v-col>
    </v-row>

    <v-divider class="my-8" />
    <AppFooter />

    <AddServiceModal v-model="showAddModal" @service-added="fetchServices" />
    <EditServiceModal v-model="showEditModal" :service="selectedService" @service-updated="onServiceUpdated" />
    <BookingModal v-model="showBookModal" :service="selectedService" />
  </v-container>
</template>
