import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// https://vite.dev/config/
export default defineConfig({
  // Register the React plugin so Vite can understand JSX/TSX files.
  plugins: [react()],
  server: {
    // Development-time proxy:
    // Any request from the React app that starts with "/api" will be forwarded
    // to the ASP.NET backend, which (per launchSettings.json) listens on
    // http://localhost:5096.
    //
    // This keeps your frontend code simple (it can call "/api/bowlers")
    // while avoiding CORS issues, because the browser only technically talks
    // to the Vite dev server.
    proxy: {
      // Forward /api requests from Vite to the ASP.NET backend.
      // Backend (per backend/backend/Properties/launchSettings.json) listens on:
      //   http://localhost:5079
      '/api': 'http://localhost:5079',
    },
  },
})
