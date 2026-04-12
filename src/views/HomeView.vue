<script setup lang="ts">
import { useRouter } from 'vue-router'
import AppFooter from '@/components/AppFooter.vue'

const router = useRouter()

const carouselSlides = [
  { title: 'About Us', subtitle: 'Learn the story behind the shop', color: '#1a1a1a' },
  { title: 'Promotions', subtitle: 'Check out our latest deals', color: '#2c2c2c' },
  { title: 'Reviews', subtitle: 'See what clients are saying', color: '#383838' },
]
</script>

<template>
  <div>
    <!-- Hero Section -->
    <v-sheet
      class="hero-section d-flex flex-column align-center justify-center text-white"
      height="420"
      color="primary"
    >
      <h1 class="text-h3 font-weight-bold mb-2">SharpSlot</h1>
      <p class="text-h6 mb-8 text-medium-emphasis text-white">Premium barbershop booking, made simple.</p>
      <v-btn
        color="secondary"
        size="x-large"
        rounded="pill"
        elevation="4"
        @click="router.push({ name: 'services' })"
      >
        Book an Appointment
      </v-btn>
    </v-sheet>

    <v-divider />

    <!-- CTA Buttons -->
    <v-container class="py-8">
      <v-row justify="center" class="ga-4">
        <v-col cols="12" sm="4" class="text-center">
          <v-card rounded="lg" elevation="2" class="pa-6" @click="router.push({ name: 'services' })" style="cursor:pointer">
            <v-icon size="48" color="primary" class="mb-3">mdi-scissors-cutting</v-icon>
            <div class="text-h6 font-weight-bold">Our Services</div>
            <div class="text-body-2 text-medium-emphasis mt-1">Browse all available cuts & styles</div>
          </v-card>
        </v-col>
        <v-col cols="12" sm="4" class="text-center">
          <v-card rounded="lg" elevation="2" class="pa-6" @click="router.push({ name: 'reviews' })" style="cursor:pointer">
            <v-icon size="48" color="secondary" class="mb-3">mdi-star</v-icon>
            <div class="text-h6 font-weight-bold">Reviews</div>
            <div class="text-body-2 text-medium-emphasis mt-1">See what our clients say</div>
          </v-card>
        </v-col>
        <v-col cols="12" sm="4" class="text-center">
          <v-card rounded="lg" elevation="2" class="pa-6" @click="router.push({ name: 'about' })" style="cursor:pointer">
            <v-icon size="48" color="accent" class="mb-3">mdi-information</v-icon>
            <div class="text-h6 font-weight-bold">About Us</div>
            <div class="text-body-2 text-medium-emphasis mt-1">Get to know the team</div>
          </v-card>
        </v-col>
      </v-row>
    </v-container>

    <v-divider />

    <!-- Photo Carousel -->
    <v-container fluid class="py-6">
      <v-carousel cycle height="300" hide-delimiter-background show-arrows="hover">
        <v-carousel-item v-for="(slide, i) in carouselSlides" :key="i">
          <v-sheet :color="slide.color" height="100%" class="d-flex flex-column align-center justify-center text-white">
            <div class="text-h5 font-weight-bold">{{ slide.title }}</div>
            <div class="text-body-1 mt-2">{{ slide.subtitle }}</div>
          </v-sheet>
        </v-carousel-item>
      </v-carousel>
    </v-container>

    <AppFooter />
  </div>
</template>

<style scoped>
.hero-section {
  background: linear-gradient(135deg, #1a1a1a 0%, #424242 100%);
}
</style>
