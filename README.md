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
- `Features`: endpoints, contratos y servicios de gastos, ingresos, menús propios, cuentas, transferencias, tarjetas, sesión y estado.
- `Features/Validation`: reglas de los datos de entrada. Cada petición se comprueba antes del endpoint; si algo no vale responde 400 con el motivo de cada campo (`errors`), sin guardar nada. Los números no pueden venir como texto y no se aceptan datos desconocidos.
- `Features/Search`: palabras, hashtags, fechas, orden y páginas, comunes a las búsquedas de gastos e ingresos.
- `Documentation`: referencia visual de la API.
- `Banking`: punto de partida para futuras conexiones bancarias.

Los repostajes de Waylet son gastos con datos propios en `refuels`: hora, estación, ahorro y saldo generado.

Los ingresos (nóminas, finiquitos, desempleo, fútbol y otros) van en `incomes`, aparte de los gastos, con su importe neto.

Todo el dinero pasa por una cuenta (`accounts`): `Bank`, `Cash` o `Wallet`, un monedero sin saldo. Las tarjetas (`cards`) pertenecen a una cuenta. Cada ingreso entra en una cuenta y cada gasto sale de otra; si se paga con tarjeta, la API pone la cuenta de la tarjeta.

El saldo es `opening_cents` más lo que entra menos lo que sale, y es nulo hasta que el usuario dice cuánto hay con `PUT /api/accounts/{id}/balance`. El detalle de una tarjeta no se resta otra vez de su total mensual. `GET /api/accounts/{id}/movements` devuelve juntos los gastos, ingresos y transferencias de una cuenta.

Pasar dinero de una cuenta propia a otra es una transferencia (`transfers`): resta en una y suma en la otra, pero no es un ingreso ni un gasto. Si una de las dos no está en la aplicación, se deja a null.

Los menús que crea el usuario van en `menus`, por área. Cada uno muestra los gastos con su categoría, o los ingresos con su tipo, `Otros: nombre`: al cambiarle el nombre también cambia en sus movimientos, y al eliminarlo se conservan.

Las tablas de la web usan `GET /api/expenses/search` y `GET /api/incomes/search`. `q` admite palabras, importes y hashtags de tipo (`luz #energía`), sin distinguir tildes ni mayúsculas, y fechas enteras o a medias (`14/12/2026`, `12/2026`, `14/12`). `from` y `to` acotan las fechas, las dos incluidas. `sort` ordena por `Date`, `Title`, `Type` o `Amount`, y `desc` elige el sentido (`true` de serie). La base de datos filtra, ordena y suma, y solo viaja la página pedida: `page` empieza en 0 y `pageSize` son 8 registros si no se indica.

Cada gasto, ingreso, transferencia, menú, tarjeta o cuenta pertenece a un usuario, identificado por un GUID aleatorio, y la API solo devuelve o modifica los del usuario de la sesión. De las tarjetas y cuentas solo se guardan un nombre y las cuatro últimas cifras, nunca el número completo. Las contraseñas se guardan como hash con sal (PBKDF2).
