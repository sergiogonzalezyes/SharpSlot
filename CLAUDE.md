# SharpSlot

A barbershop appointment booking and management system — a full rewrite of `BarberAppFrontend` (Vue 2 / Vuex / Vuetify 2) using a modern stack.

## Stack
- **Vue 3** with `<script setup>` + TypeScript
- **Vite** (build tool)
- **Vuetify 3** (UI components + theming)
- **Pinia** (state management, replaces Vuex)
- **Vue Router 4** (with auth guards)
- **Axios** via a global instance at `src/lib/api.ts`
- **FullCalendar Vue 3** (replaces `v-calendar` which was removed in Vuetify 3)

## Project context
- Rewrite of the senior-year project `BarberAppFrontend` (located at `../BarberAppFrontend`)
- Backend is a pre-existing Flask API at `https://test-2sb6bnbx7a-uc.a.run.app` (stored in `.env` as `VITE_API_URL`)
- Three user roles: `admin`, `barber`, `customer` — role-based UI and route guards throughout

## Key files
- `src/store/auth.ts` — Pinia auth store (login, register, updateProfile, logout, 10-min auto-logout)
- `src/lib/api.ts` — Axios instance with auth token interceptor and global error handler
- `src/router/index.ts` — Routes with `requiresAuth` and `roles` meta guards
- `src/plugins/vuetify.ts` — Vuetify theme (primary: #1a1a1a, secondary: #FFD700, dark mode supported)
- `src/App.vue` — Root layout: top app bar, nav drawer, theme toggle, login/logout

## Views (all in `src/views/`)
| View | Route | Auth | Notes |
|---|---|---|---|
| HomeView | `/` | no | Hero, CTA cards, carousel, AppFooter |
| LoginView | `/login` | guest only | Username + password, redirects by role |
| RegisterView | `/register` | guest only | Full registration form |
| ServicesView | `/services` | yes | Role-aware cards (Book/Edit/Disable/Remove) |
| ScheduleView | `/schedule` | yes | FullCalendar day/week/month, income chip, block slots |
| NotificationsView | `/notifications` | yes | List with mark-read, delete, detail modal |
| ProfileView | `/profile` | yes | Initials avatar, inline edit |
| BarbersView | `/barbers` | admin only | Card layout with service enable/disable switches |
| ReviewsView | `/reviews` | yes | Static review cards |FFD700
| AboutView | `/about` | no | Bio, services list, CTA |

## Components (all in `src/components/`)
- `AppFooter.vue` — Instagram + Yelp links, copyright
- `AddServiceModal.vue` — POST `/addservice`, emits `service-added`
- `EditServiceModal.vue` — PUT `/updateservice/:id`, emits `service-updated`
- `BookingModal.vue` — Multi-step: barber → date → time slot → payment
- `AddBlockModal.vue` — PUT `/addBlock/:userId/:date`, emits `slots-blocked`
- `NotificationModal.vue` — Fetches appointment details by `appointment_id`

## Auth store shape
```ts
user: {
  id: number
  username: string
  role: 'admin' | 'barber' | 'customer'
  firstName: string
  lastName: string
  email: string
  phoneNumber: string
}
```
Helpers: `isLoggedIn`, `isAdmin`, `isBarber`, `isCustomer`, `isStaff`

## Backend API (reference from old project)
Login: `POST /login` → `{ username, password }` → `{ success, user: { user_id, username, role, first_name, last_name, email, phone } }`
Register: `POST /register`
Services: `GET /services`, `GET /services/:userId`, `POST /addservice`, `PUT /updateservice/:id`, `DELETE /services/:serviceId/:userId`
Schedule: `GET /dailyappointments/:userId/:date`, `GET /weeklyappointments/:userId`, etc.
Booking: `POST /bookings`, `DELETE /cancelappointment/:id`
Notifications: `GET /notifications/:userId`, `PUT /mark-as-read/:id`
Profile: `PUT /update-profile`
Barbers: `GET /barber_crud`, `PUT /barber_crud/:barberId/services/:serviceId`
