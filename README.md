# Eventos API

API REST para gestión de eventos, reservas y venues. Construida con **.NET 10**, **Entity Framework Core** y arquitectura en capas (Clean Architecture).

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- PostgreSQL (por defecto) o SQL Server
- [Herramienta EF Core CLI](https://learn.microsoft.com/ef/core/cli/dotnet) (`dotnet-ef`)

Instalar la herramienta EF (una sola vez):

```bash
dotnet tool restore
```

## Configuración

La cadena de conexión y el proveedor de base de datos se configuran en `Eventos.Api/appsettings.json`:

| Clave | Descripción |
|-------|-------------|
| `UsePostgres` | `true` para PostgreSQL, `false` para SQL Server |
| `ConnectionStrings:DefaultConnection` | Cadena de conexión a la base de datos |
| `Cors:AllowedOrigins` | Orígenes permitidos para el frontend |

Por defecto se usa PostgreSQL en `localhost:5432`, base de datos `EventosVivos`.

## Ejecutar la API

Desde la raíz del repositorio:

```bash
dotnet build Eventos.Api.slnx
dotnet run --project Eventos.Api
```

La API queda disponible en:

- HTTP: `http://localhost:5267`
- HTTPS: `https://localhost:7187`
- OpenAPI (solo Development): `http://localhost:5267/openapi/v1.json`

## Migraciones de base de datos

Los scripts están en la carpeta `scripts/`. Ejecútalos desde la raíz del repositorio.

### Crear una migración

PowerShell:

```powershell
.\scripts\add-migration.ps1 -Name InitialCreate
```

Bash:

```bash
./scripts/add-migration.sh InitialCreate
```

### Aplicar migraciones (actualizar base de datos)

PowerShell:

```powershell
.\scripts\update-database.ps1
```

Bash:

```bash
./scripts/update-database.sh
```

Equivalente manual con `dotnet ef`:

```bash
dotnet ef migrations add <NombreMigracion> --project Eventos.Infrastructure --startup-project Eventos.Api --output-dir Persistence/Migrations
dotnet ef database update --project Eventos.Infrastructure --startup-project Eventos.Api
```

## Autenticación

Las acciones administrativas requieren un JWT obtenido en `/auth/login`. El usuario administrador se crea por seed (migración `AddUsuarios`) en la tabla `Usuarios`:

| Usuario | Contraseña |
|---------|------------|
| `admin` | `Admin123!` |

```bash
curl -X POST http://localhost:5267/auth/login -H "Content-Type: application/json" -d '{"username":"admin","password":"Admin123!"}'
```

La respuesta incluye `token`; envíalo como `Authorization: Bearer <token>` en los endpoints protegidos.

La clave de firma del JWT (`Jwt:Key` en `appsettings.json`) es un valor de desarrollo. En un despliegue real debe moverse a `dotnet user-secrets` o variables de entorno (el proyecto ya tiene `UserSecretsId` configurado).

## Endpoints principales

| Método | Ruta | Descripción | Acceso |
|--------|------|-------------|--------|
| `POST` | `/auth/login` | Iniciar sesión (devuelve JWT) | Público |
| `POST` | `/eventos` | Crear evento | **Admin** |
| `GET` | `/eventos` | Listar eventos (filtros opcionales) | Público |
| `GET` | `/eventos/{id}/reporte-ocupacion` | Reporte de ocupación | **Admin** |
| `POST` | `/reservas/reservar-entrada` | Reservar entrada | Público |
| `PATCH` | `/reservas/confirmar-pago/{id}` | Confirmar pago | **Admin** |
| `PATCH` | `/reservas/cancelar/{id}` | Cancelar reserva | Público |

Ejemplos de peticiones en `Eventos.Api/Eventos.Api.http`.

## Arquitectura

| Proyecto | Responsabilidad |
|----------|-----------------|
| **Eventos.Domain** | Entidades, reglas de dominio y errores |
| **Eventos.Application** | Casos de uso (MediatR), validaciones, contratos |
| **Eventos.Infrastructure** | EF Core, repositorios, servicios de infraestructura |
| **Eventos.Api** | Endpoints minimal API, CORS, manejo global de errores |

## Docker

Construir y ejecutar desde la raíz:

```bash
docker build -f Eventos.Api/Dockerfile -t eventos-api .
docker run -p 8080:8080 -p 8081:8081 eventos-api
```
