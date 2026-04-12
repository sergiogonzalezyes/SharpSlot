<script setup lang="ts">
function openInstagram() {
  window.open('https://instagram.com/danny_37posey?igshid=NzZlODBkYWE4Ng==', '_blank')
}
function openYelp() {
  window.open('https://www.yelp.com/biz/d-cutz-houston', '_blank')
}
</script>

<template>
  <v-footer class="d-flex flex-column align-center pa-6">
    <div class="text-subtitle-1 font-weight-medium mb-3">Follow us &amp; leave a review</div>
    <div class="d-flex ga-3 mb-3">
      <v-btn icon="mdi-instagram" variant="tonal" @click="openInstagram" />
      <v-btn icon="mdi-message-draw" variant="tonal" @click="openYelp" />
    </div>
    <div class="text-caption text-medium-emphasis">
      &copy; {{ new Date().getFullYear() }} — <strong>D-Cutz</strong>
    </div>
  </v-footer>
</template>
