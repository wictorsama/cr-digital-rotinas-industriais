import react from '@vitejs/plugin-react'
import { defineConfig } from 'vitest/config'

const api = process.env.API_URL ?? 'http://localhost:3300'

export default defineConfig({
  plugins: [react()],
  server: { proxy: { '/api': api, '/health': api } },
  test: {
    environment: 'jsdom',
    setupFiles: './src/testes/preparo.ts',
  },
})
