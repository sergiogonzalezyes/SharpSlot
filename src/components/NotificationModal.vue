<script setup lang="ts">
import { ref, watch } from 'vue'
import api from '@/lib/api'
import type { Notification } from '@/views/NotificationsView.vue'

interface AppointmentDetails {
  appointmentDateTime: string
  status: string
  email: string
  fName: string
  lName: string
  phoneNumber: string
  serviceName?: string
  servicePrice?: number
  paymentTypeName?: string
}

const props = defineProps<{ modelValue: boolean; notification: Notification | null }>()
const emit = defineEmits<{ (e: 'update:modelValue', v: boolean): void }>()

const details = ref<AppointmentDetails | null>(null)

function formatDate(iso: string) {
  return new Date(iso).toLocaleString('en-US', {
    weekday: 'short', month: 'short', day: 'numeric',
    year: 'numeric', hour: 'numeric', minute: '2-digit',
  })
}

watch(() => props.notification, async (n) => {
  details.value = null
  if (n?.appointmentId) {
    try {
      const { data } = await api.get(`/appointments/${n.appointmentId}`)
      details.value = data
    } catch { /* silent */ }
  }
}, { immediate: true })
</script>

<template>
  <v-dialog :model-value="props.modelValue" max-width="480" @update:model-value="emit('update:modelValue', $event)">
    <v-card v-if="notification" rounded="lg">
      <v-card-title class="text-h6 pt-5">{{ notification.title }}</v-card-title>
      <v-card-subtitle>{{ formatDate(notification.createdAt) }}</v-card-subtitle>
      <v-card-text>
        <p class="mb-4">{{ notification.content }}</p>

        <template v-if="details">
          <v-divider class="mb-4" />
          <div class="text-subtitle-2 font-weight-bold mb-2">Appointment Details</div>
          <v-list density="compact">
            <v-list-item :title="formatDate(details.appointmentDateTime)" subtitle="Date & Time" prepend-icon="mdi-calendar-clock" />
            <v-list-item :title="details.status" subtitle="Status" prepend-icon="mdi-information" />
            <v-list-item :title="`${details.fName} ${details.lName}`" subtitle="Customer" prepend-icon="mdi-account" />
            <v-list-item :title="details.email" subtitle="Email" prepend-icon="mdi-email" />
            <v-list-item :title="details.phoneNumber" subtitle="Phone" prepend-icon="mdi-phone" />
            <v-list-item v-if="details.serviceName" :title="details.serviceName" subtitle="Service" prepend-icon="mdi-scissors-cutting" />
            <v-list-item v-if="details.servicePrice" :title="`$${details.servicePrice}`" subtitle="Price" prepend-icon="mdi-cash" />
            <v-list-item v-if="details.paymentTypeName" :title="details.paymentTypeName" subtitle="Payment" prepend-icon="mdi-credit-card" />
          </v-list>
        </template>
      </v-card-text>
      <v-card-actions class="px-4 pb-4">
        <v-spacer />
        <v-btn color="primary" @click="emit('update:modelValue', false)">Close</v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
