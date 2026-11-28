# Comandos de la práctica: Clientes y Promociones

Los comandos de instalación y creación se ejecutan **una sola vez**; están aquí como referencia.
Salvo que se indique otra cosa, ejecútalos en PowerShell desde la carpeta `ProtectoApi`.

## 1. Instalación

| Comando | Para qué sirve |
|---|---|
| `winget install --id Microsoft.DotNet.SDK.10 --exact` | SDK de .NET 10: crear, compilar y ejecutar |
| `winget install --id Microsoft.SQLServer.2022.Express --exact --interactive` | Motor de base de datos SQL Server |
| `winget install --id Microsoft.SQLServerManagementStudio.22 --exact` | SSMS: aplicación gráfica para consultas |
| `code --install-extension ms-dotnettools.csdevkit` | Extensión de C# para VS Code |
| `code --install-extension ms-mssql.mssql` | Extensión de SQL Server para VS Code |
| `dotnet --list-sdks` | Ver los SDK instalados |

## 2. Base de datos

Ver si SQL Server está encendido:

```powershell
Get-Service 'MSSQL$SQLEXPRESS'
```

Encenderlo (PowerShell como administrador):

```powershell
Start-Service 'MSSQL$SQLEXPRESS'
```

Crear la base de datos:

```powershell
sqlcmd -S localhost\SQLEXPRESS -E -C -Q "CREATE DATABASE PracticaDb"
```

Crear tablas, índices y datos de ejemplo:

```powershell
sqlcmd -S localhost\SQLEXPRESS -E -C -b -i database\01_tablas.sql
```

Entrar a la base para escribir consultas (`GO` ejecuta, `exit` sale):

```powershell
sqlcmd -S localhost\SQLEXPRESS -E -C -d PracticaDb
```

| Parámetro | Significado |
|---|---|
| `-S` | Servidor e instancia |
| `-E` | Autenticación de Windows |
| `-C` | Confiar en el certificado del servidor |
| `-d` | Base de datos |
| `-Q` | Ejecutar una consulta y salir |
| `-i` | Ejecutar un archivo |
| `-b` | Detenerse si hay un error |

## 3. Creación del proyecto

Se ejecutaron dentro de la carpeta que contiene la solución.

| Comando | Para qué sirve |
|---|---|
| `dotnet new sln -n ClientesPromociones` | Crear la solución que agrupa los proyectos |
| `dotnet new webapi -n ClientesPromociones.Api` | Crear la API |
| `dotnet new xunit -n ClientesPromociones.Tests` | Crear el proyecto de pruebas con xUnit |
| `dotnet sln add ClientesPromociones.Api ClientesPromociones.Tests` | Añadir los proyectos a la solución |
| `dotnet add ClientesPromociones.Tests reference ClientesPromociones.Api` | Permitir que las pruebas usen la API |

## 4. Paquetes

| Comando | Para qué sirve |
|---|---|
| `dotnet add ClientesPromociones.Api package Dapper` | Ejecutar SQL y convertir filas en objetos |
| `dotnet add ClientesPromociones.Api package Microsoft.Data.SqlClient` | Conectarse a SQL Server |
| `dotnet add ClientesPromociones.Api package Swashbuckle.AspNetCore.SwaggerUI` | Pantalla de Swagger |
| `dotnet add ClientesPromociones.Api package Microsoft.AspNetCore.Authentication.JwtBearer --version "10.*"` | Seguridad con tokens JWT |
| `dotnet add ClientesPromociones.Tests package Microsoft.AspNetCore.Mvc.Testing --version "10.*"` | Levantar la API en memoria para las pruebas |

## 5. Trabajo diario

| Comando | Para qué sirve |
|---|---|
| `code .` | Abrir la carpeta actual en VS Code |
| `dotnet build` | Compilar y ver errores |
| `dotnet run --project ClientesPromociones.Api` | Ejecutar la API (`Ctrl+C` la detiene) |
| `dotnet watch --project ClientesPromociones.Api` | Ejecutar y aplicar cambios automáticamente |
| `dotnet test` | Ejecutar las pruebas |

Direcciones con la API encendida:

- Swagger: <http://localhost:5274/swagger>
- Conexión a la base: <http://localhost:5274/health/db>
- Documento OpenAPI: <http://localhost:5274/openapi/v1.json>

## 6. Token temporal (solo desarrollo)

Token de administrador:

```powershell
dotnet user-jwts create --project ClientesPromociones.Api --role Admin
```

Token sin rol (para comprobar el `403`):

```powershell
dotnet user-jwts create --project ClientesPromociones.Api
```

Guardar el token en una variable:

```powershell
$token = dotnet user-jwts create --project ClientesPromociones.Api --role Admin --output token
```

Usarlo en una petición, con la API encendida en otra terminal:

```powershell
Invoke-RestMethod http://localhost:5274/clientes -Headers @{ Authorization = "Bearer $token" }
```

En Swagger: botón **Authorize**, pegar solo el token (sin la palabra `Bearer`).
No guardes tokens reales en este archivo ni en el repositorio.

## Orden para memorizar

`dotnet new` → `dotnet add package` → `dotnet build` → `dotnet run` → `dotnet test`
