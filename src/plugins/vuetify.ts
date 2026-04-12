import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'
import { createVuetify } from 'vuetify'

export default createVuetify({
  theme: {
    defaultTheme: 'light',
    themes: {
      light: {
        colors: {
          primary: '#1a1a1a',
          secondary: '#FFD700',
          accent: '#424242',
          background: '#f5f5f5',
          surface: '#ffffff',
          error: '#B00020',
        },
      },
      dark: {
        colors: {
          primary: '#FFD700',
          secondary: '#1a1a1a',
          accent: '#bdbdbd',
          background: '#121212',
          surface: '#1e1e1e',
          error: '#CF6679',
        },
      },
    },
  },
})
