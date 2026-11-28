# Etapa 1: compilar la aplicación React
FROM node:20-alpine AS build
WORKDIR /app

COPY package*.json ./
RUN npm ci

COPY . .

# URL con la que el navegador accede a la API (inyectable en tiempo de build)
ARG VITE_API_BASE_URL=http://localhost:5005/api
ENV VITE_API_BASE_URL=$VITE_API_BASE_URL

RUN npm run build

# Etapa 2: servir los archivos estáticos con Nginx
FROM nginx:alpine AS final
COPY --from=build /app/dist /usr/share/nginx/html

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
