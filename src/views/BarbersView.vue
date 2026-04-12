<script setup lang="ts">
import { ref, onMounted } from 'vue'
import api from '@/lib/api'

interface Service { Service_ID: number; Service_Name: string; Status: 'Enabled' | 'Disabled' }
interface Barber { User_ID: number; F_Name: string; Services: Service[] }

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
    loading.value = false }
}

async function toggleService(barberId: number, serviceId: number, currentStatus: 'Enabled' | 'Disabled') {
  const newStatus = currentStatus === 'Enabled' ? 'Disabled' : 'Enabled'
  const barber = barbers.value.find(b => b.User_ID === barberId)
  const service = barber?.Services.find(s => s.Service_ID === serviceId)
  if (!service) return
  service.Status = newStatus
  try {
    await api.put(`/barber_crud/${barberId}/services/${serviceId}`, { status: newStatus })
  } catch {
    service.Status = currentStatus // revert on failure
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
      <v-col v-for="barber in barbers" :key="barber.User_ID" cols="12" md="6">
        <v-card rounded="lg" elevation="2">
          <v-card-title class="d-flex align-center ga-2">
            <v-avatar color="primary" size="36">
              <span class="text-body-2 text-white font-weight-bold">{{ barber.F_Name.charAt(0) }}</span>
            </v-avatar>
            {{ barber.F_Name }}
            <v-chip size="x-small" variant="tonal" class="ml-2">ID: {{ barber.User_ID }}</v-chip>
          </v-card-title>
          <v-card-text>
            <div class="text-subtitle-2 mb-2">Assigned Services</div>
            <v-list density="compact">
              <v-list-item v-for="service in barber.Services" :key="service.Service_ID">
                <template #prepend>
                  <v-switch
                    :model-value="service.Status === 'Enabled'"
                    color="primary"
                    density="compact"
                    hide-details
                    @change="toggleService(barber.User_ID, service.Service_ID, service.Status)"
                  />
                </template>
                <v-list-item-title>{{ service.Service_Name }}</v-list-item-title>
                <template #append>
                  <v-chip :color="service.Status === 'Enabled' ? 'success' : 'error'" size="x-small" variant="tonal">
                    {{ service.Status }}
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
