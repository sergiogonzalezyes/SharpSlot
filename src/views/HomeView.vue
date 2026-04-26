<script setup lang="ts">
import { useRouter } from 'vue-router'
import AppFooter from '@/components/AppFooter.vue'

const router = useRouter()

const carouselSlides = [
  { title: 'Our Story',      subtitle: 'Craft, community, and clean cuts since day one', color: '#232B28' },
  { title: 'Promotions',     subtitle: 'Check out our latest seasonal deals',            color: '#3D5248' },
  { title: 'Client Reviews', subtitle: 'See what our regulars are saying',               color: '#2E3D38' },
]
</script>

<template>
  <div>
    <!-- Hero -->
    <v-sheet class="hero-section d-flex flex-column align-center justify-center" height="460">
      <p class="hero-eyebrow mb-3">Premium barbershop booking</p>
      <h1 class="hero-title mb-4">
        Sharp<span class="hero-title-accent">Slot</span>
      </h1>
      <p class="hero-subtitle mb-8">Made simple. Made yours.</p>
      <v-btn
        color="secondary"
        size="large"
        rounded="pill"
        elevation="0"
        class="hero-btn"
        @click="router.push({ name: 'services' })"
      >
        Book an Appointment
      </v-btn>
    </v-sheet>

    <!-- CTA Cards -->
    <v-container class="py-10">
      <v-row justify="center" class="ga-4">
        <v-col cols="12" sm="4">
          <v-card
            rounded="xl"
            elevation="0"
            class="cta-card pa-6 text-center"
            @click="router.push({ name: 'services' })"
          >
            <div class="cta-icon-wrap mb-4">
              <v-icon size="28" color="secondary">mdi-scissors-cutting</v-icon>
            </div>
            <div class="text-h6 font-weight-semibold mb-1">Our Services</div>
            <div class="text-body-2 text-medium-emphasis">Browse all available cuts & styles</div>
          </v-card>
        </v-col>

        <v-col cols="12" sm="4">
          <v-card
            rounded="xl"
            elevation="0"
            class="cta-card pa-6 text-center"
            @click="router.push({ name: 'reviews' })"
          >
            <div class="cta-icon-wrap mb-4">
              <v-icon size="28" color="secondary">mdi-star</v-icon>
            </div>
            <div class="text-h6 font-weight-semibold mb-1">Reviews</div>
            <div class="text-body-2 text-medium-emphasis">See what our clients say</div>
          </v-card>
        </v-col>

        <v-col cols="12" sm="4">
          <v-card
            rounded="xl"
            elevation="0"
            class="cta-card pa-6 text-center"
            @click="router.push({ name: 'about' })"
          >
            <div class="cta-icon-wrap mb-4">
              <v-icon size="28" color="secondary">mdi-information</v-icon>
            </div>
            <div class="text-h6 font-weight-semibold mb-1">About Us</div>
            <div class="text-body-2 text-medium-emphasis">Get to know the team</div>
          </v-card>
        </v-col>
      </v-row>
    </v-container>

    <v-divider />

    <!-- Carousel -->
    <v-container fluid class="py-6">
      <v-carousel cycle height="280" hide-delimiter-background show-arrows="hover" :show-arrows-on-hover="true">
        <v-carousel-item v-for="(slide, i) in carouselSlides" :key="i">
          <v-sheet
            :color="slide.color"
            height="100%"
            class="d-flex flex-column align-center justify-center text-white"
          >
            <div class="text-overline text-medium-emphasis mb-2" style="color: #8FAF9F !important; letter-spacing: 0.12em;">
              SharpSlot
            </div>
            <div class="text-h5 font-weight-bold mb-2">{{ slide.title }}</div>
            <div class="text-body-1" style="opacity: 0.75;">{{ slide.subtitle }}</div>
          </v-sheet>
        </v-carousel-item>
      </v-carousel>
    </v-container>

    <AppFooter />
  </div>
</template>

<style scoped>
.hero-section {
  background: linear-gradient(150deg, #232B28 0%, #3D5248 60%, #4A6358 100%);
  text-align: center;
  padding: 0 24px;
}

.hero-eyebrow {
  font-size: 0.8rem;
  font-weight: 500;
  letter-spacing: 0.15em;
  text-transform: uppercase;
  color: #8FAF9F;
  margin: 0;
}

.hero-title {
  font-size: clamp(2.5rem, 8vw, 5rem);
  font-weight: 700;
  letter-spacing: -0.03em;
  color: #ffffff;
  line-height: 1;
  margin: 0;
}

.hero-title-accent {
  color: #8FAF9F;
}

.hero-subtitle {
  font-size: 1.1rem;
  color: rgba(255, 255, 255, 0.6);
  margin: 0;
}

.hero-btn {
  font-weight: 600;
  letter-spacing: 0.02em;
  padding: 0 32px;
  color: #232B28 !important;
}

.cta-card {
  background-color: #F4F6F5;
  border: 1px solid #DDE4E1;
  cursor: pointer;
  transition: transform 0.15s ease, box-shadow 0.15s ease;
}

.cta-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 8px 24px rgba(35, 43, 40, 0.08) !important;
}

.cta-icon-wrap {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 52px;
  height: 52px;
  border-radius: 14px;
  background-color: rgba(143, 175, 159, 0.15);
}
</style>
