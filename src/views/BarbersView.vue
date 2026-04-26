<script setup lang="ts">
import { ref, onMounted } from 'vue'
import api from '@/lib/api'

interface BarberService {
  serviceId: number
  serviceName: string
  status: 'Enabled' | 'Disabled'
}

interface Barber {
  userId: number
  fName: string
  lName: string
  services: BarberService[]
}

const barbers = ref<Barber[]>([])
const loading = ref(false)
const errorMsg = ref('')

async function fetchBarbers() {
  loading.value = true
  try {
    const { data } = await api.get('/barber_crud')
    barbers.value = typeof data === 'object' ? Object.values(data) as Barber[] : []
  } catch (e: unknown) {
    errorMsg.value = e instanceof Error ? e.message : 'Failed to load barbers.'
  } finally {
    loading.value = false
  }
}

async function toggleService(barberId: number, serviceId: number, currentStatus: 'Enabled' | 'Disabled') {
  const barber = barbers.value.find(b => b.userId === barberId)
  const service = barber?.services.find(s => s.serviceId === serviceId)
  if (!service) return
  const newStatus = currentStatus === 'Enabled' ? 'Disabled' : 'Enabled'
  service.status = newStatus
  try {
    await api.put(`/barber_crud/${barberId}/services/${serviceId}`, {})
  } catch {
    service.status = currentStatus // revert on failure
  }
}

onMounted(fetchBarbers)
</script>

<template>
  <v-container class="py-6">
    <h1 class="text-h4 font-weight-bold mb-6">Barber Management</h1>

    <v-alert v-if="errorMsg" type="error" variant="tonal" class="mb-4">{{ errorMsg }}</v-alert>

    <v-row v-if="loading" justify="center" class="py-12">
      <v-progress-circular indeterminate color="primary" size="48" />
    </v-row>

    <v-row v-else>
      <v-col v-for="barber in barbers" :key="barber.userId" cols="12" md="6">
        <v-card rounded="lg" elevation="2">
          <v-card-title class="d-flex align-center ga-2">
            <v-avatar color="primary" size="36">
              <span class="text-body-2 text-white font-weight-bold">{{ barber.fName.charAt(0) }}</span>
            </v-avatar>
            {{ barber.fName }} {{ barber.lName }}
            <v-chip size="x-small" variant="tonal" class="ml-2">ID: {{ barber.userId }}</v-chip>
          </v-card-title>
          <v-card-text>
            <div class="text-subtitle-2 mb-2">Assigned Services</div>
            <v-list density="compact">
              <v-list-item v-for="service in barber.services" :key="service.serviceId">
                <template #prepend>
                  <v-switch
                    :model-value="service.status === 'Enabled'"
                    color="primary"
                    density="compact"
                    hide-details
                    @update:model-value="toggleService(barber.userId, service.serviceId, service.status)"
                  />
                </template>
                <v-list-item-title>{{ service.serviceName }}</v-list-item-title>
                <template #append>
                  <v-chip :color="service.status === 'Enabled' ? 'success' : 'error'" size="x-small" variant="tonal">
                    {{ service.status }}
                  </v-chip>
                </template>
              </v-list-item>
            </v-list>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>
