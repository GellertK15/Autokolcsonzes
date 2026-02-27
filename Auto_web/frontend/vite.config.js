// vite.config.js
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/autok': 'http://localhost:3000',
      '/ugyfel': 'http://localhost:3000',
      '/kolcsonzes': 'http://localhost:3000',
    }
  },
});