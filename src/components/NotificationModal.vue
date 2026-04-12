<script setup lang="ts">
import { ref, watch } from 'vue'
import api from '@/lib/api'

interface Notification { id: number; title: string; content: string; created_at: string; appointment_id?: number }
interface AppointmentDetails {
  Appointment_Date_Time: string; Status: string; Email: string
  F_Name: string; L_Name: string; Phone_Number: string
  Service_Name: string; Service_Description: string; Service_Price: number
  Payment_Type_Name: string
}

const props = defineProps<{ modelValue: boolean; notification: Notification | null }>()
const emit = defineEmits<{ (e: 'update:modelValue', v: boolean): void }>()

const details = ref<AppointmentDetails | null>(null)

watch(() => props.notification, async (n) => {
  details.value = null
  if (n?.appointment_id) {
    try {
      const { data } = await api.get(`/appointments/${n.appointment_id}`)
      details.value = data
    } catch { /* silent */ }
  }
}, { immediate: true })
</script>

<template>
  <v-dialog :model-value="props.modelValue" max-width="480" @update:model-value="emit('update:modelValue', $event)">
    <v-card v-if="notification" rounded="lg">
      <v-card-title class="text-h6 pt-5">{{ notification.title }}</v-card-title>
      <v-card-subtitle>{{ notification.created_at }}</v-card-subtitle>
      <v-card-text>
        <p class="mb-4">{{ notification.content }}</p>

        <template v-if="details">
          <v-divider class="mb-4" />
          <div class="text-subtitle-2 font-weight-bold mb-2">Appointment Details</div>
          <v-list density="compact">
            <v-list-item :title="details.Appointment_Date_Time" subtitle="Date &amp; Time" prepend-icon="mdi-calendar-clock" />
            <v-list-item :title="details.Status" subtitle="Status" prepend-icon="mdi-information" />
            <v-list-item :title="`${details.F_Name} ${details.L_Name}`" subtitle="Customer" prepend-icon="mdi-account" />
            <v-list-item :title="details.Email" subtitle="Email" prepend-icon="mdi-email" />
            <v-list-item :title="details.Phone_Number" subtitle="Phone" prepend-icon="mdi-phone" />
            <v-list-item :title="details.Service_Name" subtitle="Service" prepend-icon="mdi-scissors-cutting" />
            <v-list-item :title="`$${details.Service_Price}`" subtitle="Price" prepend-icon="mdi-cash" />
            <v-list-item :title="details.Payment_Type_Name" subtitle="Payment" prepend-icon="mdi-credit-card" />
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
