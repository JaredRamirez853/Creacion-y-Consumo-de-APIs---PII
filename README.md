# MiPrimerAPI — Taller Práctico: Creación y Consumo de APIs (ASP.NET Core)

Proyecto de ejemplo para:

- Crear una **API RESTful** con ASP.NET Core.
- Organizar el código con una estructura tipo **Clean Code** (Controllers/DTOs/Models/Repositories/Services/Data).
- Conectarla a una **base de datos** con **Entity Framework Core** + **SQL Server (LocalDB)**.
- Consumir una **API externa** (ReqRes) desde nuestra API.

---

## Requisitos

- **.NET SDK** instalado (en este repo se usa `net10.0`).
- **SQL Server LocalDB** (Windows) o una instancia de SQL Server.

---

## Estructura del proyecto

Carpetas principales dentro de `MiPrimerAPI/`:

- `Controllers/`: endpoints HTTP (GET/POST/PUT/DELETE).
- `DTOs/`: objetos para entrada/salida (evitan exponer entidades directamente).
- `Models/`: entidades del dominio (tablas).
- `Repositories/`: acceso a datos (interfaces + implementaciones).
- `Services/`: lógica de negocio.
- `Data/`: `DbContext` y configuración de EF Core.

---

## Base de datos (EF Core + SQL Server)

La cadena de conexión está en `MiPrimerAPI/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MiApiDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

El contexto de EF Core está en `MiPrimerAPI/Data/AppDbContext.cs` y define:

- `DbSet<Product>` → tabla `Products`

---

## Crear la base de datos (Migraciones)

Desde la carpeta `MiPrimerAPI/` ejecuta:

```bash
dotnet tool update -g dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Si estás usando **Visual Studio**, también puedes ejecutar (Package Manager Console):

- `Add-Migration InitialCreate`
- `Update-Database`

---

## Ejecutar la API

Desde la carpeta `MiPrimerAPI/`:

```bash
dotnet run
```

En desarrollo, el proyecto expone OpenAPI/Swagger (según configuración del template).

---

## Endpoints

### Products (CRUD)

Base: `api/product`

- **GET** `api/product`  
  Devuelve lista de productos.

- **GET** `api/product/{id}`  
  Devuelve un producto por id (404 si no existe).

- **POST** `api/product`  
  Crea un producto.

Body ejemplo:

```json
{
  "name": "Teclado",
  "price": 99.99
}
```

- **PUT** `api/product/{id}`  
  Actualiza un producto (204 si ok, 404 si no existe).

- **DELETE** `api/product/{id}`  
  Elimina un producto (204 si ok, 404 si no existe).

---

### Consumo de API externa (ReqRes)

Base: `api/external`

- **GET** `api/external/users?page=1`  
  Consume `https://reqres.in/api/users?page=1` y devuelve una lista deserializada de usuarios.

---

## Notas de Clean Code (por qué esta estructura)

- **Controllers**: solo orquestan la request/response (HTTP).
- **Services**: reglas de negocio (validaciones, transformaciones, etc.).
- **Repositories**: encapsulan el acceso a la base de datos (facilita pruebas y cambios).
- **DTOs**: controlan qué datos entran/salen por la API.

---

## Sugerencia de pruebas rápidas

Puedes probar con:

- Swagger/OpenAPI
- Postman
- Archivo `MiPrimerAPI/MiPrimerAPI.http` (si lo abres en el IDE)

