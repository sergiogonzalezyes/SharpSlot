<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import FullCalendar from '@fullcalendar/vue3'
import dayGridPlugin from '@fullcalendar/daygrid'
import timeGridPlugin from '@fullcalendar/timegrid'
import interactionPlugin from '@fullcalendar/interaction'
import type { CalendarOptions, EventClickArg, DatesSetArg } from '@fullcalendar/core'
import { useAuthStore } from '@/store/auth'
import api from '@/lib/api'
import AddBlockModal from '@/components/AddBlockModal.vue'

interface CustomerInfo {
  customerUserId: number
  email: string
  firstName: string
  lastName: string
  phoneNumber: string
}

interface ServiceInfo {
  serviceId: number
  serviceName: string
  serviceDescription: string
  servicePrice: number
  serviceDuration: string
}

interface AppointmentInfo {
  id: number
  appointmentDateTime: string
  appointmentEndDateTime: string
  status: string
  paymentMethod: string | null
  customer: CustomerInfo
  service: ServiceInfo | null
}

interface TimeSlot { slotNumber: number; startTime: string; endTime: string }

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
  events.value.reduce((sum, e) => sum + (e.extendedProps?.data?.service?.servicePrice ?? 0), 0)
)

const incomeLabel = computed(() =>
  view.value === 'timeGridDay' ? 'Daily Income' : view.value === 'timeGridWeek' ? 'Weekly Income' : 'Monthly Income'
)

async function fetchAppointmentEvents(date: string) {
  const isDaily = view.value === 'timeGridDay'
  const url = isDaily
    ? `/dailyappointments/${auth.user?.id}/${date}`
    : `/weeklyappointments/${auth.user?.id}`
  const { data } = await api.get(url)
  const appts: AppointmentInfo[] = data.appointments ?? []
  return appts.map(a => ({
    title: a.service?.serviceName ?? 'Appointment',
    start: a.appointmentDateTime,
    end:   a.appointmentEndDateTime,
    color: '#5c9bd6',
    extendedProps: { data: a },
  }))
}

async function fetchBlockedEvents(date: string) {
  const { data } = await api.get(`/unavailabletimeslots/${auth.user?.id}/${date}`)
  const slotsObj = data.unavailable_time_slots ?? {}
  return Object.values(slotsObj).map((s: unknown) => {
    const slot = s as { startTime: string; endTime: string }
    return {
      title: 'Blocked',
      start: `${date}T${slot.startTime}`,
      end:   `${date}T${slot.endTime}`,
      color: '#e57373',
    }
  })
}

async function loadAvailableSlots(date: string) {
  try {
    const { data } = await api.get(`/availabletimeslots/${auth.user?.id}/${date}`)
    availableSlots.value = Object.keys(data.available_time_slots ?? {}).map(k => ({
      slotNumber: parseInt(k),
      startTime: data.available_time_slots[k].startTime,
      endTime:   data.available_time_slots[k].endTime,
    }))
  } catch { /* silent */ }
}

async function refresh(date: string) {
  events.value = []
  const [apptEvents, blockedEvents] = await Promise.all([
    fetchAppointmentEvents(date).catch(() => [] as typeof events.value),
    fetchBlockedEvents(date).catch(() => [] as typeof events.value),
    loadAvailableSlots(date),
  ])
  events.value = [...apptEvents, ...blockedEvents]
}

function onEventClick(info: EventClickArg) {
  const data = info.event.extendedProps?.data as AppointmentInfo | undefined
  if (data) {
    selectedEvent.value = data
    showEventCard.value = true
  }
}

function onDateChange(info: DatesSetArg) {
  currentDate.value = info.startStr.split('T')[0]
  view.value = info.view.type as typeof view.value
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
  slotMaxTime: '20:00:00',
  scrollTime: '08:00:00',
  events: events.value,
  eventClick: onEventClick,
  datesSet: onDateChange,
  height: 'calc(100vh - 196px)',
  expandRows: true,
}))

onMounted(() => refresh(currentDate.value))
</script>

<template>
  <v-container class="pt-4 pb-0">
    <v-row align="center" class="mb-3">
      <v-col>
        <h1 class="text-h4 font-weight-bold">Schedule</h1>
      </v-col>
      <v-col cols="auto">
        <v-chip color="success" variant="tonal" size="large">
          {{ incomeLabel }}: ${{ totalIncome.toFixed(2) }}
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

    <!-- Event detail dialog -->
    <v-dialog v-model="showEventCard" max-width="420">
      <v-card v-if="selectedEvent" rounded="lg">
        <v-card-title class="text-h6 pt-5">Appointment Details</v-card-title>
        <v-card-text>
          <v-chip :color="selectedEvent.status === 'Cancelled' ? 'error' : 'success'" class="mb-4" size="small">
            {{ selectedEvent.status }}
          </v-chip>

          <div class="text-subtitle-2 font-weight-bold mb-1">Customer</div>
          <v-list density="compact" class="mb-3">
            <v-list-item :title="`${selectedEvent.customer.firstName} ${selectedEvent.customer.lastName}`" prepend-icon="mdi-account" />
            <v-list-item :title="selectedEvent.customer.email" prepend-icon="mdi-email" />
            <v-list-item :title="selectedEvent.customer.phoneNumber" prepend-icon="mdi-phone" />
          </v-list>

          <template v-if="selectedEvent.service">
            <div class="text-subtitle-2 font-weight-bold mb-1">Service</div>
            <v-list density="compact">
              <v-list-item :title="selectedEvent.service.serviceName" prepend-icon="mdi-scissors-cutting" />
              <v-list-item :title="`$${selectedEvent.service.servicePrice} · ${selectedEvent.service.serviceDuration}`" prepend-icon="mdi-cash" />
              <v-list-item v-if="selectedEvent.paymentMethod" :title="selectedEvent.paymentMethod" prepend-icon="mdi-credit-card" />
            </v-list>
          </template>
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
.fc .fc-button-primary {
  background-color: rgb(var(--v-theme-primary)) !important;
  border-color: rgb(var(--v-theme-primary)) !important;
}
.fc .fc-event { cursor: pointer; }
</style>
