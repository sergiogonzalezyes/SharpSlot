<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import FullCalendar from '@fullcalendar/vue3'
import dayGridPlugin from '@fullcalendar/daygrid'
import timeGridPlugin from '@fullcalendar/timegrid'
import interactionPlugin from '@fullcalendar/interaction'
import type { CalendarOptions, EventClickArg } from '@fullcalendar/core'
import { useAuthStore } from '@/store/auth'
import api from '@/lib/api'
import AddBlockModal from '@/components/AddBlockModal.vue'

interface AppointmentInfo {
  id: number
  appointment_date_time: string
  status: string
  payment_method: string
  customer: { customer_user_id: number; email: string; first_name: string; last_name: string; phone_number: string }
  service: { service_name: string; service_description: string; service_price: number; service_duration: number }
}

interface TimeSlot { slotNumber: number; start_time: string; end_time: string }

const auth = useAuthStore()

const currentDate = ref(new Date().toISOString().split('T')[0])
const view = ref<'timeGridDay' | 'timeGridWeek' | 'dayGridMonth'>('timeGridDay')
const events = ref<{ title: string; start: string; end: string; color: string; extendedProps?: { data?: AppointmentInfo } }[]>([])
const availableSlots = ref<TimeSlot[]>([])

const showBlockModal = ref(false)
const showEventCard = ref(false)
const selectedEvent = ref<AppointmentInfo | null>(null)
const cancelling = ref(false)

const totalIncome = computed(() =>
  events.value.reduce((sum, e) => sum + (e.extendedProps?.data?.service?.service_price ?? 0), 0)
)

async function loadAppointments(date: string) {
  try {
    const viewMap: Record<string, string> = {
      timeGridDay: 'daily',
      timeGridWeek: 'weekly',
      dayGridMonth: 'monthly',
    }
    const type = viewMap[view.value] ?? 'daily'
    const url = type === 'daily'
      ? `/dailyappointments/${auth.user?.id}/${date}`
      : `/${type}appointments/${auth.user?.id}`
    const { data } = await api.get(url)
    const appts = data.appointments ?? []
    events.value = appts.map((a: { service: { service_name: string }; appointment_date_time: string; appointment_end_date_time: string; [key: string]: unknown }) => ({
      title: a.service.service_name,
      start: a.appointment_date_time,
      end: a.appointment_end_date_time,
      color: '#5c9bd6',
      extendedProps: { data: a },
    }))
  } catch { /* silent */ }
}

async function loadBlockedSlots(date: string) {
  try {
    const { data } = await api.get(`/blockedtimeslots/${auth.user?.id}/${date}`)
    if (data && Object.keys(data).length) {
      const blocked = Object.values(data).map((s: unknown) => {
        const slot = s as { start_time: string; end_time: string }
        return { title: 'Blocked', start: slot.start_time, end: slot.end_time, color: '#e57373' }
      })
      events.value = [...events.value, ...blocked]
    }
  } catch { /* silent */ }
}

async function loadAvailableSlots(date: string) {
  try {
    const { data } = await api.get(`/availabletimeslots/${auth.user?.id}/${date}`)
    availableSlots.value = Object.keys(data.available_time_slots ?? {}).map(k => ({
      slotNumber: parseInt(k),
      ...data.available_time_slots[k],
    }))
  } catch { /* silent */ }
}

async function refresh(date: string) {
  events.value = []
  await Promise.all([loadAppointments(date), loadBlockedSlots(date), loadAvailableSlots(date)])
}

function onEventClick(info: EventClickArg) {
  const data = info.event.extendedProps?.data as AppointmentInfo | undefined
  if (data) {
    selectedEvent.value = data
    showEventCard.value = true
  }
}

function onDateChange(info: { startStr: string }) {
  currentDate.value = info.startStr.split('T')[0]
  refresh(currentDate.value)
}

async function cancelAppointment() {
  if (!selectedEvent.value) return
  cancelling.value = true
  try {
    await api.delete(`/cancelappointment/${selectedEvent.value.id}`)
    selectedEvent.value.status = 'Cancelled'
    showEventCard.value = false
    refresh(currentDate.value)
  } catch { /* silent */ }
  finally { cancelling.value = false }
}

const calendarOptions = computed<CalendarOptions>(() => ({
  plugins: [dayGridPlugin, timeGridPlugin, interactionPlugin],
  initialView: view.value,
  initialDate: currentDate.value,
  headerToolbar: {
    left: 'prev,next today',
    center: 'title',
    right: 'timeGridDay,timeGridWeek,dayGridMonth',
  },
  slotMinTime: '08:00:00',
  events: events.value,
  eventClick: onEventClick,
  datesSet: onDateChange,
  height: 'auto',
}))

onMounted(() => refresh(currentDate.value))
</script>

<template>
  <v-container class="py-6">
    <v-row align="center" class="mb-4">
      <v-col>
        <h1 class="text-h4 font-weight-bold">Schedule</h1>
      </v-col>
      <v-col cols="auto">
        <v-chip color="success" variant="tonal" size="large">
          Daily Income: ${{ totalIncome }}
        </v-chip>
      </v-col>
      <v-col cols="auto">
        <v-btn color="primary" prepend-icon="mdi-cancel" @click="showBlockModal = true">
          Block Time
        </v-btn>
      </v-col>
    </v-row>

    <v-card rounded="lg" elevation="2" class="pa-2">
      <FullCalendar :options="calendarOptions" />
    </v-card>

    <!-- Event detail card -->
    <v-dialog v-model="showEventCard" max-width="420">
      <v-card v-if="selectedEvent" rounded="lg">
        <v-card-title class="text-h6 pt-5">Appointment Details</v-card-title>
        <v-card-text>
          <v-chip :color="selectedEvent.status === 'Cancelled' ? 'error' : 'success'" class="mb-4" size="small">
            {{ selectedEvent.status }}
          </v-chip>

          <div class="text-subtitle-2 font-weight-bold mb-1">Customer</div>
          <v-list density="compact" class="mb-3">
            <v-list-item :title="`${selectedEvent.customer.first_name} ${selectedEvent.customer.last_name}`" prepend-icon="mdi-account" />
            <v-list-item :title="selectedEvent.customer.email" prepend-icon="mdi-email" />
            <v-list-item :title="selectedEvent.customer.phone_number" prepend-icon="mdi-phone" />
          </v-list>

          <div class="text-subtitle-2 font-weight-bold mb-1">Service</div>
          <v-list density="compact">
            <v-list-item :title="selectedEvent.service.service_name" prepend-icon="mdi-scissors-cutting" />
            <v-list-item :title="`$${selectedEvent.service.service_price} · ${selectedEvent.service.service_duration} min`" prepend-icon="mdi-cash" />
            <v-list-item :title="selectedEvent.payment_method" prepend-icon="mdi-credit-card" />
          </v-list>
        </v-card-text>
        <v-card-actions class="px-4 pb-4">
          <v-btn variant="text" @click="showEventCard = false">Close</v-btn>
          <v-spacer />
          <v-btn
            v-if="selectedEvent.status !== 'Cancelled'"
            color="error"
            variant="tonal"
            :loading="cancelling"
            @click="cancelAppointment"
          >
            Cancel Appointment
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <AddBlockModal
      v-model="showBlockModal"
      :available-time-slots="availableSlots"
      :selected-date="currentDate"
      @slots-blocked="refresh(currentDate)"
    />
  </v-container>
</template>

<style>
/* FullCalendar theme overrides */
.fc .fc-button-primary {
  background-color: rgb(var(--v-theme-primary)) !important;
  border-color: rgb(var(--v-theme-primary)) !important;
}
.fc .fc-event {
  cursor: pointer;
}
</style>
