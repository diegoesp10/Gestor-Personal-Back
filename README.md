# GestorPersonal · API

API de gastos personales con ASP.NET Core 11 (minimal API), EF Core 11 y SQL Server. La web está en [Gestor-Personal-Front](https://github.com/diegoesp10/Gestor-Personal-Front).

## Puesta en marcha

Necesitas el SDK de .NET 11 y SQL Server.

1. Guarda la conexión en `secrets.json`, fuera del repositorio:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DatabaseConnection" "Data Source=localhost;Initial Catalog=GestorPersonal;Integrated Security=True;Encrypt=False"
   ```

2. Crea la base de datos con `powershell -ExecutionPolicy Bypass -File .\preparar-bd.ps1`.
3. Abre `GestorPersonal.slnx` y pulsa F5, o ejecuta `dotnet run`. La API arranca en http://localhost:5190 y `/docs` muestra los endpoints (solo en desarrollo).
4. Guarda la respuesta que permite crear usuarios y abre `/crearusuario` en la web. Sin ella, el alta está cerrada:

   ```powershell
   dotnet user-secrets set "Signup:Answer" "tu-respuesta"
   ```

Fuera de desarrollo, define la conexión con la variable de entorno `ConnectionStrings__DatabaseConnection` y la respuesta con `Signup__Answer`.

## Migraciones

- Crear: `dotnet ef migrations add NombreDelCambio -o Data/Migrations`
- Aplicar: `dotnet ef database update`

## Estructura

- `Domain`: entidades y reglas.
- `Data`: contexto, configuración de tablas y migraciones.
- `Features`: endpoints, contratos y servicios de gastos, tarjetas y cuentas, sesión y estado.
- `Documentation`: referencia visual de la API.
- `Banking`: punto de partida para futuras conexiones bancarias.

Cada gasto, tarjeta o cuenta pertenece a un usuario, y la API solo devuelve o modifica los del usuario de la sesión. De las tarjetas y cuentas solo se guardan un nombre y las cuatro últimas cifras, nunca el número completo. Las contraseñas se guardan como hash con sal (PBKDF2).
