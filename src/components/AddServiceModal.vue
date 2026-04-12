<script setup lang="ts">
import { ref, reactive } from 'vue'
import api from '@/lib/api'

const props = defineProps<{ modelValue: boolean }>()
const emit = defineEmits<{
  (e: 'update:modelValue', v: boolean): void
  (e: 'service-added'): void
}>()

const loading = ref(false)
const errorMsg = ref('')
const form = reactive({ Service_Name: '', Service_Description: '', Service_Price: '', Service_Duration: '' })

async function submit() {
  errorMsg.value = ''
  loading.value = true
  try {
    await api.post('/addservice', form)
    emit('service-added')
    close()
  } catch (e: unknown) {
    errorMsg.value = e instanceof Error ? e.message : 'Failed to add service.'
  } finally {
    loading.value = false
  }
}

function close() {
  Object.assign(form, { Service_Name: '', Service_Description: '', Service_Price: '', Service_Duration: '' })
  emit('update:modelValue', false)
}
</script>

<template>
  <v-dialog :model-value="props.modelValue" max-width="500" @update:model-value="emit('update:modelValue', $event)">
    <v-card rounded="lg">
      <v-card-title class="text-h6 pt-5">Add Service</v-card-title>
      <v-card-text>
        <v-alert v-if="errorMsg" type="error" variant="tonal" density="compact" class="mb-4">{{ errorMsg }}</v-alert>
        <v-form @submit.prevent="submit">
          <v-text-field v-model="form.Service_Name" label="Service Name" variant="outlined" class="mb-3" required />
          <v-text-field v-model="form.Service_Description" label="Description" variant="outlined" class="mb-3" required />
          <v-text-field v-model="form.Service_Price" label="Price ($)" type="number" variant="outlined" class="mb-3" required />
          <v-text-field v-model="form.Service_Duration" label="Duration (min)" type="number" variant="outlined" required />
        </v-form>
      </v-card-text>
      <v-card-actions class="px-4 pb-4">
        <v-spacer />
        <v-btn variant="text" @click="close">Cancel</v-btn>
        <v-btn color="primary" :loading="loading" @click="submit">Add Service</v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
