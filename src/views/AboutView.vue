<script setup lang="ts">
import { useRouter } from 'vue-router'
import AppFooter from '@/components/AppFooter.vue'

const router = useRouter()

const services = [
  'Classic Haircuts',
  'Modern & Trendy Styles',
  'Beard Trimming & Shaping',
  'Hot Towel Shaves',
  'Facial Massages',
  'Special Events & Wedding Services',
]
</script>

<template>
  <div>
    <v-container class="py-8" style="max-width:800px">
      <!-- Header -->
      <v-row align="center" class="mb-8" no-gutters>
        <v-col cols="auto" class="mr-5">
          <v-avatar size="120" color="primary">
            <v-icon size="64" color="white">mdi-account</v-icon>
          </v-avatar>
        </v-col>
        <v-col>
          <h1 class="text-h4 font-weight-bold">About Danny</h1>
          <p class="text-subtitle-1 text-medium-emphasis">The Barber Extraordinaire</p>
        </v-col>
      </v-row>

      <!-- Bio -->
      <v-card rounded="lg" elevation="2" class="mb-6">
        <v-card-text class="pa-6">
          <p class="text-body-1">
            Welcome to Danny's world of precision and style. Having served countless satisfied customers since 2010,
            Danny is known for his dedication to perfection and the individualized attention he gives to every client.
          </p>
        </v-card-text>
      </v-card>

      <!-- Services -->
      <v-card rounded="lg" elevation="2" class="mb-6">
        <v-card-title class="pa-5 pb-2">Services Offered</v-card-title>
        <v-card-text class="pa-5 pt-0">
          <v-row dense>
            <v-col v-for="s in services" :key="s" cols="12" sm="6">
              <v-list-item :title="s" density="compact" prepend-icon="mdi-check-circle" />
            </v-col>
          </v-row>
        </v-card-text>
      </v-card>

      <!-- Philosophy -->
      <v-card rounded="lg" elevation="2" class="mb-8">
        <v-card-title class="pa-5 pb-2">Danny's Philosophy</v-card-title>
        <v-card-text class="pa-5 pt-0">
          <p class="text-body-1">
            Danny believes that a haircut is not just about changing your look, but about enhancing your personality
            and boosting your confidence. Whether you're here for a quick trim or a complete makeover, Danny ensures
            that you leave the chair feeling better than ever.
          </p>
        </v-card-text>
      </v-card>

      <!-- CTA -->
      <div class="text-center">
        <v-btn color="primary" size="large" rounded="pill" @click="router.push({ name: 'services' })">
          Book an Appointment
        </v-btn>
      </div>
    </v-container>

    <AppFooter />
  </div>
</template>