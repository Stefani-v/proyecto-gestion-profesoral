# frontend/Dockerfile — imagen del frontend (React + Vite en modo desarrollo)
#
# Este Dockerfile asume el proyecto Vite estándar y lo levanta con
# `npm run dev`; el docker-compose monta ./frontend:/app para recarga en
# caliente. Si la estructura del frontend cambia, ajusta el CMD.

FROM node:22

WORKDIR /app

# Primero las dependencias: si solo cambia el código .tsx, esta capa se
# conserva y `npm install` no se repite en cada build.
COPY package*.json ./
RUN npm install

# El código entra por volumen desde el compose (./frontend:/app),
# igual que la API.

# Vite escucha en 0.0.0.0 (adentro del contenedor hay que exponerse afuera
# del localhost) — el compose lo mapea al 8034 de la máquina.
EXPOSE 5173

CMD ["npm", "run", "dev", "--", "--host", "0.0.0.0"]
