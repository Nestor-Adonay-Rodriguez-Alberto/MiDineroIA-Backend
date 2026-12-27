# MiDineroIA: API

Backend de [MiDineroIA](https://github.com/Nestor-Adonay-Rodriguez-Alberto/MiDineroIA-Frontend), una app de finanzas personales por chat. Recibe un mensaje o la foto de una factura, extrae los datos con IA y guarda el gasto para que la persona lo confirme.

[![Animación del recorrido de una factura por la API, el almacenamiento, el OCR, la IA y la base de datos](https://raw.githubusercontent.com/Nestor-Adonay-Rodriguez-Alberto/MiDineroIA-Frontend/HEAD/docs/img/recorrido.gif)](https://nestor-adonay-rodriguez-alberto.github.io/MiDineroIA-Frontend/)

**[Abrir el diagrama interactivo](https://nestor-adonay-rodriguez-alberto.github.io/MiDineroIA-Frontend/)** para ver qué clases, tablas y servicios usa cada endpoint.

## Tecnologías

- Azure Functions v4 (isolated worker) con .NET 8
- Entity Framework Core 8 y SQL Server
- Claude Haiku 4.5 para interpretar mensajes y facturas
- Azure Computer Vision (Read v3.2) para leer el texto de las fotos
- Azure Blob Storage para guardar las fotos
- JWT para las sesiones y BCrypt para las contraseñas

## Endpoints

Todos requieren `Authorization: Bearer <token>`, excepto los de `/api/auth`.

| Método | Ruta | Qué hace |
|---|---|---|
| POST | `/api/auth/register` | Crea una cuenta |
| POST | `/api/auth/login` | Inicia sesión y devuelve el token |
| POST | `/api/chat` | Procesa un mensaje o una factura |
| GET | `/api/chat/history` | Devuelve el historial del chat |
| PUT | `/api/transactions/{id}/confirm` | Confirma una transacción |
| PUT | `/api/transactions/{id}` | Edita y confirma una transacción |
| DELETE | `/api/transactions/{id}` | Elimina una transacción |
| GET | `/api/dashboard?year=2026&month=12` | Devuelve el resumen del mes |
| PUT | `/api/budgets` | Crea o actualiza un presupuesto |
| GET | `/api/categories` | Lista las categorías |
| POST | `/api/categories` | Crea una categoría personal |

## Arquitectura

```text
MiDineroIA_Backend/
├── Functions/        endpoints HTTP: validan el token y los datos
├── Application/      casos de uso, DTOs e interfaces de servicios
├── Domain/           entidades, constantes e interfaces
├── Infrastructure/   EF Core, repositorios, seguridad y servicios externos
└── CrossCutting/     autenticación, utilidades y prompts de la IA
```

## Ejecutar en local

Necesitas:

- .NET 8 SDK y [Azure Functions Core Tools v4](https://learn.microsoft.com/azure/azure-functions/functions-run-local)
- SQL Server o SQL Server Express
- [Azurite](https://learn.microsoft.com/azure/storage/common/storage-use-azurite), con un contenedor llamado `receipts`
- Una clave de la [API de Claude](https://platform.claude.com) y un recurso de Azure Computer Vision. Ambos servicios pueden generar costos.

> Este repositorio contiene solo el código. El script de la base de datos no se incluye, y EF Core no la crea: se conecta a una existente.

1. Clona el repositorio:

   ```bash
   git clone https://github.com/Nestor-Adonay-Rodriguez-Alberto/MiDineroIA-Backend.git
   cd MiDineroIA-Backend/MiDineroIA_Backend
   ```

2. Crea `local.settings.json` en esa carpeta. Git lo ignora: no subas tus claves.

   ```json
   {
     "IsEncrypted": false,
     "Values": {
       "AzureWebJobsStorage": "UseDevelopmentStorage=true",
       "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
       "SQL_CONNECTION_STRING": "Server=localhost\\SQLEXPRESS;Database=MiDineroIA-dev;Trusted_Connection=True;TrustServerCertificate=True;",
       "CLAUDE_API_KEY": "<tu-clave>",
       "CLAUDE_MODEL": "claude-haiku-4-5-20251001",
       "OCR_KEY": "<tu-clave>",
       "OCR_ENDPOINT": "<url-de-tu-recurso>",
       "BLOB_CONNECTION_STRING": "UseDevelopmentStorage=true",
       "BLOB_CONTAINER_NAME": "receipts",
       "JWT_SECRET": "<texto-aleatorio-de-32-caracteres-o-mas>",
       "JWT_ISSUER": "MiDineroIA",
       "JWT_EXPIRATION_DAYS": "7"
     },
     "Host": {
       "LocalHttpPort": 7071,
       "CORS": "http://localhost:4200"
     }
   }
   ```

3. Con Azurite corriendo, inicia la API:

   ```bash
   func start
   ```

La API queda en `http://localhost:7071`. Para la interfaz, sigue el README del [frontend](https://github.com/Nestor-Adonay-Rodriguez-Alberto/MiDineroIA-Frontend).

## Autor

[Nestor Rodriguez](https://github.com/Nestor-Adonay-Rodriguez-Alberto)
