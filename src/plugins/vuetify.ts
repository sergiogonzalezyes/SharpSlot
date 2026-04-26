import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'
import { createVuetify } from 'vuetify'

export default createVuetify({
  theme: {
    defaultTheme: 'light',
    themes: {
      light: {
        colors: {
          primary:    '#232B28',
          secondary:  '#8FAF9F',
          accent:     '#5C7A6E',
          background: '#F4F6F5',
          surface:    '#FFFFFF',
          error:      '#B85C52',
          success:    '#6A9E82',
          warning:    '#C4A96B',
          info:       '#6E9AB5',
        },
      },
      dark: {
        colors: {
          primary:    '#8FAF9F',
          secondary:  '#2A3530',
          accent:     '#B5CEC4',
          background: '#141A18',
          surface:    '#1C2420',
          error:      '#D4786E',
          success:    '#7BB890',
          warning:    '#D4B97A',
          info:       '#88B4CC',
        },
      },
    },
  },
})
