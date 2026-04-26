<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useAuthStore } from '@/store/auth'
import api from '@/lib/api'
import NotificationModal from '@/components/NotificationModal.vue'

export interface Notification {
  id: number
  appointmentId: number
  title: string
  content: string
  createdAt: string
  status: 'Read' | 'Unread'
}

const auth = useAuthStore()
const notifications = ref<Notification[]>([])
const loading = ref(false)
const selectedNotification = ref<Notification | null>(null)
const showModal = ref(false)

async function fetchNotifications() {
  loading.value = true
  try {
    const { data } = await api.get(`/notifications/${auth.user?.id}`)
    notifications.value = data.notifications
  } catch { /* silent */ }
  finally { loading.value = false }
}

function openNotification(n: Notification) {
  selectedNotification.value = n
  showModal.value = true
}

async function markAsRead(n: Notification) {
  try {
    await api.put(`/mark-as-read/${n.id}`)
    n.status = 'Read'
  } catch { /* silent */ }
}

async function markAllAsRead() {
  try {
    await api.put('/mark-all-as-read', { notificationIds: notifications.value.map(n => n.id) })
    notifications.value.forEach(n => (n.status = 'Read'))
  } catch { /* silent */ }
}

function removeNotification(n: Notification) {
  notifications.value = notifications.value.filter(x => x.id !== n.id)
}

function clearAll() {
  notifications.value = []
}

function formatDate(iso: string) {
  return new Date(iso).toLocaleString('en-US', {
    month: 'short', day: 'numeric', year: 'numeric',
    hour: 'numeric', minute: '2-digit',
  })
}

onMounted(fetchNotifications)
</script>

<template>
  <v-container class="py-6">
    <v-row justify="center">
      <v-col cols="12" md="7">
        <v-card rounded="lg" elevation="2">
          <v-toolbar color="primary" density="compact">
            <v-toolbar-title class="text-white">Notifications</v-toolbar-title>
            <v-spacer />
            <v-btn variant="text" color="white" size="small" @click="markAllAsRead">Mark All Read</v-btn>
            <v-btn variant="text" color="white" size="small" @click="clearAll">Clear All</v-btn>
          </v-toolbar>

          <v-progress-linear v-if="loading" indeterminate color="primary" />

          <v-list v-if="notifications.length">
            <template v-for="(n, i) in notifications" :key="n.id">
              <v-list-item
                :class="n.status === 'Unread' ? 'bg-green-lighten-5' : ''"
                style="cursor:pointer"
                @click="openNotification(n)"
              >
                <template #prepend>
                  <v-icon :color="n.status === 'Unread' ? 'success' : 'grey'">
                    {{ n.status === 'Unread' ? 'mdi-bell-ring' : 'mdi-bell' }}
                  </v-icon>
                </template>
                <v-list-item-title class="font-weight-medium">{{ n.title }}</v-list-item-title>
                <v-list-item-subtitle>{{ formatDate(n.createdAt) }}</v-list-item-subtitle>
                <v-list-item-subtitle class="text-truncate">{{ n.content }}</v-list-item-subtitle>
                <template #append>
                  <v-btn icon="mdi-check" size="small" variant="text" @click.stop="markAsRead(n)" />
                  <v-btn icon="mdi-delete" size="small" variant="text" color="error" @click.stop="removeNotification(n)" />
                </template>
              </v-list-item>
              <v-divider v-if="i < notifications.length - 1" />
            </template>
          </v-list>

          <v-card-text v-else class="text-center text-medium-emphasis py-10">
            <v-icon size="48" class="mb-3">mdi-bell-off</v-icon>
            <div>No notifications</div>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>

    <NotificationModal v-model="showModal" :notification="selectedNotification" />
  </v-container>
</template>
