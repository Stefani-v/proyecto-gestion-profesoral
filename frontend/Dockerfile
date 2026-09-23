# Dockerfile del frontend — modo desarrollo con Vite.
# En runtime ./frontend se monta como volumen en /app: Vite recarga en
# caliente lo que Sofía edita (sin recompilar la imagen).
FROM node:22

WORKDIR /app

# Instalar dependencias declaradas en package.json (caché de build).
COPY package.json package-lock.json* ./
RUN npm install

# Copiar el resto del código (el volumen lo reemplaza al correr, pero deja
# la imagen válida por sí sola).
COPY . .

EXPOSE 5173

# --host 0.0.0.0: el dev server de Vite escucha solo en localhost por
# defecto y no sería alcanzable desde el navegador.
CMD ["npm", "run", "dev", "--", "--host", "0.0.0.0"]