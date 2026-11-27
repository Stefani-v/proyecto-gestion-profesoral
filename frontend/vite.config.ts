import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// Las llamadas del navegador van a /api y Vite las reenvía (proxy) a la API,
// así el frontend nunca toca la BD (constitución Art. 2). La API también
// habilita CORS, pero el navegador usa este proxy y no lo necesita.
//
// ¿A dónde reenviar? Depende de DÓNDE corre Vite:
//   · Dentro del compose (docker compose up --build): la API es el
//     servicio "api" de la red, puerto 8080.
//   · Local en la máquina (npm run dev): la API está en localhost:8036.
// Se escoge con VITE_API_PROXY (por defecto, la forma del compose).
const proxyTarget =
  process.env.VITE_API_PROXY ?? "http://api:8080";

export default defineConfig({
  plugins: [react()],
  server: {
    host: "0.0.0.0",
    port: 5173,
    strictPort: true,
    proxy: {
      "/api": { target: proxyTarget, changeOrigin: true },
    },
  },
});