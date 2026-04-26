<script setup lang="ts">
import { ref, watch } from 'vue'
import { useAuthStore } from '@/store/auth'
import api from '@/lib/api'

interface TimeSlot { slotNumber: number; startTime: string; endTime: string }

const props = defineProps<{
  modelValue: boolean
  availableTimeSlots: TimeSlot[]
  selectedDate: string
}>()
const emit = defineEmits<{
  (e: 'update:modelValue', v: boolean): void
  (e: 'slots-blocked'): void
}>()

const auth = useAuthStore()
const selected = ref<TimeSlot[]>([])
const loading = ref(false)
const errorMsg = ref('')

function formatTime(t: string) {
  const [h, m] = t.split(':').map(Number)
  const period = h >= 12 ? 'PM' : 'AM'
  return `${h % 12 || 12}:${String(m).padStart(2, '0')} ${period}`
}

async function save() {
  loading.value = true
  errorMsg.value = ''
  try {
    await api.put(`/addBlock/${auth.user?.id}/${props.selectedDate}`,
      selected.value.map(s => ({ startTime: s.startTime, endTime: s.endTime }))
    )
    emit('slots-blocked')
    close()
  } catch (e: unknown) {
    errorMsg.value = e instanceof Error ? e.message : 'Failed to block time slots.'
  } finally {
    loading.value = false
  }
}

function close() {
  selected.value = []
  emit('update:modelValue', false)
}

watch(() => props.modelValue, (v) => { if (!v) selected.value = [] })
</script>

<template>
  <v-dialog :model-value="props.modelValue" max-width="400" @update:model-value="emit('update:modelValue', $event)">
    <v-card rounded="lg">
      <v-card-title class="text-h6 pt-5">Block Time Slots</v-card-title>
      <v-card-subtitle>{{ selectedDate }}</v-card-subtitle>
      <v-card-text>
        <v-alert v-if="errorMsg" type="error" variant="tonal" density="compact" class="mb-3">{{ errorMsg }}</v-alert>
        <v-alert v-if="!availableTimeSlots?.length" type="info" variant="tonal" density="compact">
          No available time slots for this date.
        </v-alert>
        <v-list v-else>
          <v-list-item v-for="slot in availableTimeSlots" :key="slot.slotNumber" density="compact">
            <template #prepend>
              <v-checkbox-btn v-model="selected" :value="slot" />
            </template>
            <v-list-item-title>
              {{ formatTime(slot.startTime) }} – {{ formatTime(slot.endTime) }}
            </v-list-item-title>
          </v-list-item>
        </v-list>
      </v-card-text>
      <v-card-actions class="px-4 pb-4">
        <v-spacer />
        <v-btn variant="text" @click="close">Cancel</v-btn>
        <v-btn color="primary" :loading="loading" :disabled="!selected.length" @click="save">
          Block Selected
        </v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
