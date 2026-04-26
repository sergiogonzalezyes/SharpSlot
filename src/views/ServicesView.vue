<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useAuthStore } from '@/store/auth'
import api from '@/lib/api'
import AddServiceModal from '@/components/AddServiceModal.vue'
import EditServiceModal from '@/components/EditServiceModal.vue'
import BookingModal from '@/components/BookingModal.vue'
import AppFooter from '@/components/AppFooter.vue'

export interface Service {
  serviceId: number
  serviceName: string
  serviceDescription: string
  servicePrice: number
  serviceDuration: string
  serviceIsActive: boolean
  image?: string
}

export interface Barber {
  userId: number
  fName: string
  lName: string
  phoneNumber: string
  services: Service[]
}

const auth = useAuthStore()
const services = ref<Service[]>([])
const loading = ref(false)
const errorMsg = ref('')

const showAddModal = ref(false)
const showEditModal = ref(false)
const showBookModal = ref(false)
const selectedService = ref<Service | null>(null)
const isDialogActive = ref(false)
const barberServices = ref<Barber[]>([])

async function fetchServices() {
  loading.value = true
  errorMsg.value = ''
  try {

    if (auth.isAdmin) {
      const { data } = await api.get('/services/admin')
      services.value = (data.services as Service[]).map((s, i) => ({
        ...s,
        image: `sample${(i % 3) + 1}.png`,
      }))
    } else {
      const { data } = await api.get('/services')
      services.value = (data.services as Service[]).map((s, i) => ({
        ...s,
        image: `sample${(i % 3) + 1}.png`,
      }))
    }
  } catch (e: unknown) {
    errorMsg.value = e instanceof Error ? e.message : 'Failed to load services.'
    
  } finally {
    loading.value = false

  }
}


async function fetchBarberServices() {
  loading.value = true
  errorMsg.value = ''
  try {
    const { data } = await api.get('/barber_crud')
    const barbers = Object.values(data)

    barberServices.value = (barbers as Barber[]).map((s) => ({
      ...s,
    })) 
  } catch (e: unknown) {
    errorMsg.value = e instanceof Error ? e.message : 'Failed to load barber services.'
  } finally {
    loading.value = false
  }
}

async function deleteService(id: number) {
  try {
    await api.delete(`/services/${id}/${auth.user?.id}`)
    isDialogActive.value = false
    const idx = services.value.findIndex(s => s.serviceId === id)
    if (idx !== -1) services.value[idx] = { ...services.value[idx], serviceIsActive: false}

  } catch (e: unknown) { 
    errorMsg.value = e instanceof Error ? e.message : 'Something went wrong deleting service. '
    isDialogActive.value = false
  }
}

async function disableService(service: Service) {
  try {
    await api.put(`/services/disable/${service.serviceId}/${auth.user?.id}`)
  } catch { /* silent */ }
}


async function enableService(service: Service) {
  try {
    await api.put(`/services/enable/${service.serviceId}/${auth.user?.id}`)
    const idx = services.value.findIndex(s => s.serviceId === service.serviceId)
    if (idx !== -1) services.value[idx] = { ...services.value[idx], serviceIsActive: true}
  } catch (e: unknown) { 
    errorMsg.value = e instanceof Error ? e.message : 'Something went wrong enabling service. '
  }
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
  const idx = services.value.findIndex(s => s.serviceId === updated.serviceId)
  if (idx !== -1) services.value[idx] = { ...services.value[idx], ...updated }
}


async function confirmDelete(service: Service) {
  selectedService.value = service
  errorMsg.value = ''
  await fetchBarberServices()

  barberServices.value = barberServices.value.filter(barber => barber.services?.some(s => s.serviceId === service.serviceId))
  
  isDialogActive.value = true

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
      <v-col v-for="service in services" :key="service.serviceId" cols="12" sm="6" md="4">
        <v-card rounded="lg" elevation="2" height="100%" class="d-flex flex-column" :style="{ opacity: service.serviceIsActive ? 1 : 0.5}">
          <v-img :src="`/${service.image}`" height="160" cover>
            <template #error>
              <v-sheet height="160" color="grey-lighten-3" class="d-flex align-center justify-center">
                <v-icon size="48" color="grey">mdi-scissors-cutting</v-icon>
              </v-sheet>
            </template>
          </v-img>

          <v-card-title class="text-center pb-1">{{ service.serviceName }}</v-card-title>
          <v-card-text class="text-center flex-grow-1">
            <p class="text-body-2 text-medium-emphasis mb-2">{{ service.serviceDescription }}</p>
            <p class="text-h6 font-weight-bold">${{ service.servicePrice }}</p>
            <p class="text-caption text-medium-emphasis">{{ service.serviceDuration }}</p>
          </v-card-text>

          <v-card-actions class="justify-center pa-3 flex-wrap ga-2">
            <v-btn v-if="!auth.isStaff" color="primary" variant="tonal" @click="openBook(service)">
              Book Now
            </v-btn>
            <v-btn v-if="auth.isAdmin && service.serviceIsActive" color="secondary" variant="tonal" @click="openEdit(service)">
              Edit
            </v-btn>
            <v-btn v-if="auth.isBarber && service.serviceIsActive" color="warning" variant="tonal" @click="disableService(service)">
              Disable
            </v-btn>
            <v-btn v-if="auth.isAdmin && service.serviceIsActive" color="error" variant="tonal" @click="confirmDelete(service)">
              Remove
            </v-btn>
            <v-btn v-if="auth.isAdmin && !service.serviceIsActive" color="secondary" variant="tonal" @click="enableService(service)">
              Enable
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
    <v-dialog v-model="isDialogActive"  max-width="500">

      <v-card title="Confirm Delete">
        <v-card-text>
          Are you sure you would like to delete this service?
        </v-card-text>
        <v-card-text>
          {{ selectedService?.serviceName }} - ${{ selectedService?.servicePrice}}
        </v-card-text>

        <v-card-text v-if="barberServices.length !== 0">
          The following barbers offer this service
          <p v-for="barber in barberServices" :key="barber.userId">
            {{ barber.fName }}
          </p>
        </v-card-text>

        <v-card-text v-else>
          <p>
              barbers don't offer this service. but if you remove they can't offer
          </p>
        </v-card-text>

        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn 
            color="primary"
            variant="tonal"
            text="Cancel"
            @click="isDialogActive = false"
          ></v-btn>
          <v-btn
            text="Delete"
            color="error"
            variant="tonal"
            @click="deleteService(selectedService?.serviceId)"
          ></v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-container>
</template>

