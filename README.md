# Invoice Notifier

Sistema de notificación de facturas: consulta las facturas pendientes en **MongoDB**, envía **correos de
recordatorio** a los clientes según su estado y actualiza el estado de cada factura. Incluye un **panel web**
(React) para ver el resumen de facturas, el buzón de notificaciones y disparar el proceso.

## Stack tecnológico

| Capa | Tecnología | Versión |
|---|---|---|
| Backend | ASP.NET Core (C#) | .NET 10 |
| Persistencia | MongoDB (Atlas) | Driver 3.14.1 |
| Correo | SMTP (MailKit) | 5.0.0 |
| Frontend | React + Vite | React 19.3 / Vite 8.4 |
| Pruebas | xUnit + Moq | xUnit 2.9.3 |

## Arquitectura (resumen)

El backend sigue **Clean Architecture (puertos y adaptadores)**, separado en cuatro proyectos:

```
invoice-notifier-api/
├── InvoiceNotifier.Domain/          # Entidades y reglas de negocio (sin dependencias externas)
├── InvoiceNotifier.Application/     # Casos de uso y DTOs
├── InvoiceNotifier.Infrastructure/  # Acceso a MongoDB, envío de correo (SMTP/simulador) y seeder
├── InvoiceNotifier.UnitTests/       # Pruebas unitarias (xUnit + Moq)
└── invoice-notifier-api/            # API web: controladores, DI, CORS, Swagger
```

El frontend (`frontend/`) es una SPA en React que consume la API vía HTTP/JSON.

## Requisitos

- SDK de .NET 10 o superior
- Node.js 20 o superior
- Una instancia de MongoDB (Atlas) con su cadena de conexión
- (Opcional) credenciales SMTP; si no se configuran, el envío se **simula**

## Ejecutar en local

### 1. Backend

```bash
cd invoice-notifier-api/invoice-notifier-api

# Configurar secretos (una sola vez, no quedan en el código)
dotnet user-secrets init
dotnet user-secrets set "MongoDbSettings:ConnectionString" "<tu-cadena-de-conexion>"
dotnet user-secrets set "SmtpSettings:Username" "<correo>"        # opcional
dotnet user-secrets set "SmtpSettings:Password" "<app-password>"  # opcional

# Ejecutar
dotnet run --launch-profile https
```

Alternativa con variables de entorno (PowerShell):

```powershell
$env:MongoDbSettings__ConnectionString = "<tu-cadena>"
$env:SmtpSettings__Username = "<correo>"
$env:SmtpSettings__Password = "<app-password>"
dotnet run
```

La API queda en `https://localhost:7152` (y `http://localhost:5005`). Swagger en la raíz `/`.

### 2. Frontend

```bash
cd frontend
npm install
npm run dev
```

Abre `http://localhost:5173`. El frontend ya apunta a la API (ver `frontend/.env`).

### 3. Probar el flujo

1. Pulsa **"Inicializar BD (1 Clic)"** → crea 3 clientes, 4 facturas y la plantilla de correo.
2. Pulsa **"Procesar Recordatorios"** → envía los correos y actualiza los estados.

## Ejecutar con Docker

```bash
# 1. Copiar y rellenar las variables de entorno
cp .env.example .env

# 2. Levantar ambos servicios
docker compose up --build
```

- Frontend: `http://localhost:5173`
- API: `http://localhost:5005`

## Variables de entorno

| Variable | Obligatoria | Descripción |
|---|---|---|
| `MongoDbSettings__ConnectionString` | Sí | Cadena de conexión a MongoDB. |
| `MongoDbSettings__DatabaseName` | No | Nombre de la BD (default `invoiceNotifierDb`). |
| `SmtpSettings__Username` | No | Usuario SMTP. Si vacío, se simula el envío. |
| `SmtpSettings__Password` | No | Contraseña SMTP. Si vacía, se simula el envío. |
| `SmtpSettings__Host` / `Port` / `SenderName` / `EnableSsl` | No | Config SMTP (hay valores por defecto en `appsettings.json`). |

## Endpoints de la API

| Método | Ruta | Descripción |
|---|---|---|
| `POST` | `/api/Database/initialize` | Reinicia la BD con datos de ejemplo. |
| `GET` | `/api/Invoices` | Resumen de todas las facturas. |
| `GET` | `/api/Invoices/inbox` | Buzón de recordatorios enviados por cliente. |
| `POST` | `/api/Invoices/process-reminders` | Procesa las facturas en primer/segundo recordatorio: envía correo y actualiza estado. |

## Máquina de estados de la factura

| Estado | Al procesar |
|---|---|
| `primerrecordatorio` | Envía "Primer Recordatorio" → pasa a `segundorecordatorio` |
| `segundorecordatorio` | Envía "Segundo Recordatorio" → pasa a `desactivado` |
| `desactivado` / `pagada` | No se notifican (estados finales) |

## Pruebas

```bash
cd invoice-notifier-api/InvoiceNotifier.UnitTests
dotnet test
```

9 pruebas unitarias cubren la máquina de estados, el envío exitoso/fallido, la desactivación del cliente y el
rellenado de plantillas.

---

Para más detalle sobre la arquitectura, las decisiones de diseño y el despliegue, consulta el documento
**`Invoice-Notifier-Arquitectura-y-Decisiones.docx`**.
