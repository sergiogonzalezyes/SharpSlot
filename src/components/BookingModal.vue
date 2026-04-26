<script setup lang="ts">
import { ref, watch, onMounted } from 'vue'
import { useAuthStore } from '@/store/auth'
import api from '@/lib/api'
import type { Service } from '@/views/ServicesView.vue'

interface BarberOption { id: number; name: string }
interface TimeSlot { slotNumber: number; startTime: string; endTime: string }
interface PaymentMethod { id: number; name: string }

const props = defineProps<{ modelValue: boolean; service: Service | null }>()
const emit = defineEmits<{ (e: 'update:modelValue', v: boolean): void }>()

const auth = useAuthStore()
const loading = ref(false)
const errorMsg = ref('')
const successMsg = ref('')

const selectedBarber = ref<number | null>(null)
const selectedDate = ref<string | null>(null)
const selectedTimeSlot = ref<number | null>(null)
const selectedPayment = ref<number | null>(null)

const barbers = ref<BarberOption[]>([])
const availableDates = ref<string[]>([])
const rawTimeSlots = ref<TimeSlot[]>([])
const formattedTimeSlots = ref<(TimeSlot & { display: string })[]>([])
const paymentMethods = ref<PaymentMethod[]>([])

function formatTime(t: string) {
  const [h, m] = t.split(':').map(Number)
  const period = h >= 12 ? 'PM' : 'AM'
  return `${h % 12 || 12}:${String(m).padStart(2, '0')} ${period}`
}

async function fetchBarbers() {
  if (!props.service) return
  try {
    const { data } = await api.get(`/service/${props.service.serviceId}/availability`)
    const seen = new Set<number>()
    barbers.value = (data as { barberId: number; barberName: string }[])
      .filter(b => { if (seen.has(b.barberId)) return false; seen.add(b.barberId); return true })
      .map(b => ({ id: b.barberId, name: b.barberName }))
  } catch { /* silent */ }
}

async function fetchDates() {
  if (!selectedBarber.value) return
  selectedDate.value = null
  selectedTimeSlot.value = null
  try {
    const { data } = await api.get(`/schedule/${selectedBarber.value}/available-dates`)
    availableDates.value = data.available_dates
  } catch { /* silent */ }
}

async function fetchTimeSlots() {
  if (!selectedBarber.value || !selectedDate.value) return
  selectedTimeSlot.value = null
  try {
    const { data } = await api.get(`/schedule/${selectedBarber.value}/available-time-slots?date=${selectedDate.value}`)
    rawTimeSlots.value = Object.keys(data.available_time_slots).map(k => ({
      slotNumber: parseInt(k),
      startTime: data.available_time_slots[k].startTime,
      endTime:   data.available_time_slots[k].endTime,
    }))
    formattedTimeSlots.value = rawTimeSlots.value.map(s => ({
      ...s,
      display: `${formatTime(s.startTime)} – ${formatTime(s.endTime)}`,
    }))
  } catch { /* silent */ }
}

async function fetchPaymentMethods() {
  try {
    const { data } = await api.get('/payment-methods')
    paymentMethods.value = data.payment_methods
  } catch { /* silent */ }
}

async function submit() {
  const slot = rawTimeSlots.value.find(s => s.slotNumber === selectedTimeSlot.value)
  if (!slot || !props.service) return

  errorMsg.value = ''
  loading.value = true
  try {
    await api.post('/bookings', {
      firstName:     auth.user?.firstName,
      lastName:      auth.user?.lastName,
      email:         auth.user?.email,
      phone:         auth.user?.phoneNumber,
      barberId:      selectedBarber.value,
      date:          selectedDate.value,
      startTime:     slot.startTime,
      endTime:       slot.endTime,
      serviceId:     props.service.serviceId,
      customerId:    auth.user?.id,
      paymentMethod: selectedPayment.value,
    })
    successMsg.value = 'Booking confirmed!'
    setTimeout(() => close(), 1500)
  } catch (e: unknown) {
    errorMsg.value = e instanceof Error ? e.message : 'Booking failed. Please try again.'
  } finally {
    loading.value = false
  }
}

function close() {
  selectedBarber.value = null
  selectedDate.value = null
  selectedTimeSlot.value = null
  selectedPayment.value = null
  barbers.value = []
  availableDates.value = []
  rawTimeSlots.value = []
  formattedTimeSlots.value = []
  errorMsg.value = ''
  successMsg.value = ''
  emit('update:modelValue', false)
}

watch(() => props.service, (s) => { if (s) fetchBarbers() }, { immediate: true })
watch(selectedBarber, fetchDates)
watch(selectedDate, fetchTimeSlots)
onMounted(fetchPaymentMethods)
</script>

<template>
  <v-dialog :model-value="props.modelValue" max-width="520" @update:model-value="emit('update:modelValue', $event)">
    <v-card rounded="lg">
      <v-card-title class="text-h6 pt-5">
        Book: {{ service?.serviceName }}
      </v-card-title>

      <v-card-text>
        <v-alert v-if="errorMsg" type="error" variant="tonal" density="compact" class="mb-4">{{ errorMsg }}</v-alert>
        <v-alert v-if="successMsg" type="success" variant="tonal" density="compact" class="mb-4">{{ successMsg }}</v-alert>

        <v-row dense class="mb-2">
          <v-col cols="6">
            <v-text-field :model-value="auth.user?.firstName" label="First Name" variant="outlined" density="compact" readonly />
          </v-col>
          <v-col cols="6">
            <v-text-field :model-value="auth.user?.lastName" label="Last Name" variant="outlined" density="compact" readonly />
          </v-col>
        </v-row>
        <v-text-field :model-value="auth.user?.email" label="Email" variant="outlined" density="compact" class="mb-3" readonly />
        <v-text-field :model-value="auth.user?.phoneNumber" label="Phone" variant="outlined" density="compact" class="mb-4" readonly />

        <v-select v-model="selectedBarber" :items="barbers" item-title="name" item-value="id"
          label="Select a Barber" variant="outlined" class="mb-3" />
        <v-select v-model="selectedDate" :items="availableDates" label="Select a Date"
          variant="outlined" class="mb-3" :disabled="!selectedBarber" />
        <v-select v-model="selectedTimeSlot" :items="formattedTimeSlots" item-title="display" item-value="slotNumber"
          label="Select a Time" variant="outlined" class="mb-3" :disabled="!selectedDate" />
        <v-select v-model="selectedPayment" :items="paymentMethods" item-title="name" item-value="id"
          label="Payment Method" variant="outlined" :disabled="!selectedTimeSlot" />
      </v-card-text>

      <v-card-actions class="px-4 pb-4">
        <v-spacer />
        <v-btn variant="text" @click="close">Cancel</v-btn>
        <v-btn color="primary" :loading="loading" :disabled="!selectedTimeSlot || !selectedPayment" @click="submit">
          Confirm Booking
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
