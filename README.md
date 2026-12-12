# GestorPersonal · API

API de gastos personales con ASP.NET Core 11 (minimal API), EF Core 11 y SQL Server. La web está en [Gestor-Personal-Front](https://github.com/diegoesp10/Gestor-Personal-Front).

## Puesta en marcha

Necesitas el SDK de .NET 11 y SQL Server.

1. Guarda la conexión en `secrets.json`, fuera del repositorio:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:Gestor" "Data Source=localhost;Initial Catalog=GestorPersonal;Integrated Security=True;Encrypt=False"
   ```

2. Crea la base de datos con `powershell -ExecutionPolicy Bypass -File .\preparar-bd.ps1`.
3. Abre `GestorPersonal.slnx` y pulsa F5, o ejecuta `dotnet run`. La API arranca en http://localhost:5190 y `/docs` muestra los endpoints (solo en desarrollo).
4. Crea el primer usuario desde la web. El alta se cierra en cuanto existe uno.

Fuera de desarrollo, define la conexión con la variable de entorno `ConnectionStrings__Gestor`.

## Migraciones

- Crear: `dotnet ef migrations add NombreDelCambio -o Data/Migrations`
- Aplicar: `dotnet ef database update`

Si existe `datos/inicial.json`, sus gastos se importan una sola vez al aplicar las migraciones. Esa carpeta está ignorada porque contiene datos personales.

## Estructura

- `Domain`: entidades y reglas.
- `Data`: contexto, configuración de tablas, migraciones e importación inicial.
- `Features`: endpoints, contratos y servicios de gastos, sesión y estado.
- `Documentation`: referencia visual de la API.
- `Banking`: punto de partida para futuras conexiones bancarias.

Las contraseñas se guardan como hash con sal (PBKDF2).
