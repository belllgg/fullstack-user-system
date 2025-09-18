# Prueba Técnica - Desarrollador

## Descripción
Aplicación web fullstack desarrollada con Angular y .NET 8 para consultar y visualizar usuarios desde una base de datos SQL Server.

---

## Arquitectura

### Backend (.NET 8)
- **Capa de Presentación:** Web API REST (PruebaSD.API)
- **Capa de Negocios:** Lógica de aplicación (PruebaSD.Business)
- **Capa de Datos:** Acceso a base de datos (PruebaSD.DataAccess)
- **Entidades:** Modelos de datos (PruebaSD.Entities)

### Frontend (Angular 17+)
- Componentes con Angular standalone
- Servicios para consumo de APIs
- Tipado con TypeScript

---

## Base de Datos
- **Motor:** SQL Server LocalDB
- **Base de datos:** PruebaSD

### Estructura de tabla Usuario
```sql
CREATE TABLE Usuario (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Activo BIT DEFAULT 1
);
```

---

## Tecnologías

### Backend
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- C#

### Frontend
- Angular 17+
- TypeScript
- HTML5 & CSS3
- RxJS

---

## Estructura del proyecto
```
Prueba_Tecnica/
├── PruebaSD.API/
├── PruebaSD.Business/
├── PruebaSD.DataAccess/
├── PruebaSD.Entities/
└── PruebaSD.Web/
    └── src/app/
        ├── components/
        ├── interfaces/
        └── services/
```

---

## Instalación y ejecución

### Prerrequisitos
- .NET 8 SDK
- Node.js (versión LTS)
- SQL Server LocalDB
- Angular CLI

### Configuración de base de datos
```sql
CREATE DATABASE PruebaSD;
GO
USE PruebaSD;
GO
CREATE TABLE Usuario (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Activo BIT DEFAULT 1
);
INSERT INTO Usuario VALUES
('Juan', 'Pérez', 'juan.perez@email.com', '1990-05-15', 1),
('María', 'González', 'maria.gonzalez@email.com', '1985-08-22', 1);
```

### Ejecutar Backend
1. Abrir solución en Visual Studio
2. Establecer PruebaSD.API como proyecto de inicio
3. Ejecutar (F5)
4. API disponible en: https://localhost:7031

### Ejecutar Frontend
```bash
cd PruebaSD.Web
npm install
ng serve
```
Aplicación disponible en: http://localhost:4200

---

## Uso de la aplicación
1. Abrir la aplicación en el navegador
2. Hacer clic en el botón "Buscar"
3. Visualizar los usuarios en la tabla de resultados

---

## API Endpoints

### GET /api/usuario
- **Descripción:** Obtiene todos los usuarios
- **URL:** https://localhost:7031/api/usuario
- **Response:** Array de objetos Usuario

```json
[
  {
    "id": 1,
    "nombre": "Juan",
    "apellido": "Pérez",
    "email": "juan.perez@email.com",
    "fechaNacimiento": "1990-05-15",
    "activo": true
  }
]
```

---

## Testing
Para probar la API:
1. Ejecutar el proyecto PruebaSD.API
2. Navegar a https://localhost:7031/swagger
3. Probar el endpoint GET /api/usuario

---

## Configuración
- **Cadena de conexión:** Configurable en appsettings.json
- **CORS:** Configurado para http://localhost:4200

### Patrones implementados
- Repository Pattern
- Dependency Injection
- Separation of Concerns

---

Desarrollado como prueba técnica.
