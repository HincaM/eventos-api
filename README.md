# Eventos API

API para la gestión de eventos y reservas de entradas.

## Cómo ejecutar el proyecto en local

### Requisitos previos

- .NET 10 SDK
- SQL Server (local o accesible en red)

### Pasos

1. Clonar el repositorio y abrir una terminal en la carpeta raíz (donde está `Eventos.Api.slnx`).
2. Revisar la cadena de conexión en `Eventos.Api/appsettings.json` (`ConnectionStrings:DefaultConnection`) y ajustarla si tu SQL Server no usa los valores por defecto.
3. Restaurar los paquetes:
   ```
   dotnet restore Eventos.Api.slnx
   ```
4. Crear la base de datos aplicando las migraciones:
   ```
   dotnet ef database update --project Eventos.Infrastructure --startup-project Eventos.Api
   ```
5. Levantar la API:
   ```
   dotnet run --project Eventos.Api
   ```
   La API queda disponible en `http://localhost:5267` (o `https://localhost:7187`).
6. Para probar los endpoints a mano, se puede usar el archivo `Eventos.Api/Eventos.Api.http`.

### Correr las pruebas

```
dotnet test Eventos.Api.slnx
```

## Arquitectura

El proyecto está organizado con **arquitectura hexagonal** (puertos y adaptadores), separando la lógica de negocio de las implementaciones técnicas para facilitar el mantenimiento y las pruebas.

- **Eventos.Domain**: 
Contiene las entidades y reglas de negocio. Este proyecto no tiene dependencias de otros proyectos o alguna tecnologías específica.
- **Eventos.Application**: 
Contiene los casos de uso de la aplicación, comandos, consultas, validaciones y contratos (puertos) desacoplandese de infraestructure.
- **Eventos.Infrastructure**: 
Implementa los contratos definidos en Application (adaptadores). Aquí se encuentra la configuración de Entity Framework, acceso a SQL Server, autenticación JWT y demás servicios de infraestructura.contraseñas, etc.
- **Eventos.Api**: 
Expone los endpoints HTTP y configura la inyección de dependencias, autenticación y demás componentes necesarios para ejecutar la aplicación.

## Tecnologías utilizadas

- **.NET 10 / ASP.NET Core** — framework principal de la API.
- **Entity Framework Core (SQL Server)** — acceso a la base de datos.
- **MediatR** — para organizar los casos de uso (comandos y consultas) de forma desacoplada.
- **FluentValidation** — validación de datos de entrada.
- **ErrorOr** — manejo de resultados y errores de negocio sin excepciones.
- **JWT (JSON Web Tokens)** — autenticación de usuarios.
- **xUnit + NSubstitute** — pruebas unitarias.
- **Pruebas de integración** sobre la propia API, levantando la aplicación en memoria.
