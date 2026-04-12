<script setup lang="ts">
import AppFooter from '@/components/AppFooter.vue'

const reviews = [
  {
    name: 'John Doe',
    text: 'Danny is the best barber I have ever had. His attention to detail is unmatched and every haircut feels personalized.',
    initials: 'JD',
    color: 'primary',
  },
  {
    name: 'Jane Smith',
    text: 'I was nervous about getting a short cut, but Danny made it look fantastic! So pleased with the results.',
    initials: 'JS',
    color: 'secondary',
  },
  {
    name: 'Miguel Gomez',
    text: 'Danny has an amazing touch when it comes to styling. My hair has never looked better. Definitely coming back!',
    initials: 'MG',
    color: 'success',
  },
]
</script>

<template>
  <div>
    <v-container class="py-8">
      <h1 class="text-h4 font-weight-bold text-center mb-8">What Our Clients Say</h1>
      <v-row justify="center">
        <v-col v-for="(review, i) in reviews" :key="i" cols="12" sm="6" md="4">
          <v-card rounded="lg" elevation="2" height="100%" class="d-flex flex-column">
            <v-card-text class="d-flex flex-column align-center pa-6 flex-grow-1">
              <v-avatar :color="review.color" size="72" class="mb-4">
                <span class="text-h6 text-white font-weight-bold">{{ review.initials }}</span>
              </v-avatar>
              <div class="d-flex mb-3">
                <v-icon v-for="n in 5" :key="n" color="secondary" size="18">mdi-star</v-icon>
              </div>
              <p class="text-body-1 text-center text-medium-emphasis">"{{ review.text }}"</p>
            </v-card-text>
            <v-card-title class="text-center pb-4 pt-0">{{ review.name }}</v-card-title>
          </v-card>
        </v-col>
      </v-row>
    </v-container>
    <AppFooter />
  </div>
</template>
