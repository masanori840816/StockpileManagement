import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite';
import { VitePWA } from 'vite-plugin-pwa';

// https://vite.dev/config/
export default defineConfig({
  base: '/stockpiles/',
  build: {
    outDir: '../StockpileManagement.Api/wwwroot',
    emptyOutDir: true,
  },
  plugins: [react(),
    VitePWA({
      registerType: 'autoUpdate',
      includeAssets: ['favicon.ico', 'app_icon_180.png'],
      manifest: {
        name: 'Stockpile Management',
        short_name: 'Stockpile Management',
        description: 'Manage your stockpiles',
        theme_color: '#ffffff',
        background_color: '#ffffff',
        display: 'standalone',
        icons: [
          {
            src: 'app_icon_192.png',
            sizes: '192x192',
            type: 'image/png'
          },
          {
            src: 'app_icon_512.png',
            sizes: '512x512',
            type: 'image/png'
          }
        ]
      }
    })],
  server: {
    proxy: {
      '/stockpiles/api': 'http://localhost:5286'
    },
  },
})
