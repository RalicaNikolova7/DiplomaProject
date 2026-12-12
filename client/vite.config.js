import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      // Заявките към /api отиват при сървъра
      '/api': 'http://localhost:5032',
    },
  },
})