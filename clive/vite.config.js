import { defineConfig } from 'vite';
import plugin from '@vitejs/plugin-react';

// https://vitejs.dev/config/
export default defineConfig({
    plugins: [plugin()],
    server: {
        port: 61287,
        proxy: {
            // Proxy API requests to the ASP.NET backend running locally.
            // The backend in this solution exposes endpoints at http://localhost:5219 (HTTP for dev)
            '/api': {
                target: 'http://localhost:5219',
                changeOrigin: true,
            },
        },
    }
})