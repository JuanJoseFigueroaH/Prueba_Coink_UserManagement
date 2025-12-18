# User Management API

## 📋 Descripción

API RESTful para gestión de usuarios desarrollada en C# con .NET 9, implementando Arquitectura Hexagonal, Patrones de Diseño y Principios SOLID. Utiliza PostgreSQL como base de datos y Stored Procedures.

## 📦 Requisitos Previos

- .NET 9 SDK
- PostgreSQL 12+

## 🚀 Configuración e Instalación

### 1. Ejecutar Scripts de Base de Datos

Ejecutar los scripts SQL en orden desde pgAdmin o psql:

```bash
psql -U postgres
\i Database/01_CreateDatabase.sql
\c UserManagementDB
\i Database/02_CreateTables.sql
\i Database/03_InsertInitialData.sql
\i Database/04_CreateStoredProcedures.sql
```

### 2. Configurar Cadena de Conexión

Editar `UserManagement.API/appsettings.json` y cambiar `TU_PASSWORD`:

```json
{
  "ConnectionStrings": {
    "PostgreSqlConnection": "Host=localhost;Port=5432;Database=UserManagementDB;Username=postgres;Password=TU_PASSWORD"
  }
}
```

### 3. Ejecutar el Proyecto

```bash
dotnet restore
dotnet build
cd UserManagement.API
dotnet run
```

La API estará disponible en: **https://localhost:5001**

## 🧪 Ejecutar Pruebas Unitarias

```bash
dotnet test
```