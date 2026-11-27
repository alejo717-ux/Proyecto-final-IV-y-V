# AutoTaller Pro

Sistema integral de gestión para taller automotriz (API REST en ASP.NET Core .NET 10, cliente de escritorio en Windows Forms, frontend web modular en HTML5/CSS3/JS y base de datos MariaDB).

## Arquitectura
- `src/AutoTaller.Entidades`: Modelos de dominio, interfaces base y DTOs.
- `src/AutoTaller.Datos`: Acceso a MariaDB mediante `MySqlConnector`.
- `src/AutoTaller.Negocio`: Lógica de negocio, seguridad JWT/BCrypt, caché y reportes.
- `src/AutoTaller.Api`: Minimal API REST.
- `src/AutoTaller.Desktop`: Cliente Windows Forms (consume la API vía HTTP).
- `src/AutoTaller.Pruebas`: Pruebas unitarias con xUnit.
- `web/`: Frontend web modular (puerto `5500`).
- `sql/`: Scripts de esquema, datos semilla y vistas para MariaDB.
- `scripts/`: Scripts Bash de automatización del flujo de trabajo.

## Arranque rápido
1. Copiar `src/AutoTaller.Api/appsettings.example.json` a `src/AutoTaller.Api/appsettings.Local.json` y colocar las credenciales locales.
2. Cargar la base de datos: `taller-db`
3. Levantar API y Web: `taller-dev`
