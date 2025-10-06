Proyecto .NET 6 Web API - BoticaOnlineAPI
Estructura: carpetas en inglés (Controllers, Services, Repositories, Data, DTOs, Helpers, Middleware)
Modelos en español: Producto.cs, Cliente.cs, Pedido.cs, DetallePedido.cs, RecetaMedica.cs, Usuario.cs

Instrucciones rápidas:
1. Descomprime el ZIP y abre la carpeta BoticaOnlineAPI en VS Code.
2. Asegúrate de tener .NET 6 SDK, MySQL local y dotnet-ef instalado.
3. En appsettings.json la conexión MySQL ya está configurada con:
   Server=localhost;Port=3306;Database=botica_db;User=root;Password=root;
   Cambia si necesitas.
4. En la terminal:
   dotnet restore
   dotnet tool install --global dotnet-ef --version 6.*
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   dotnet run

Swagger: /swagger

Si hay errores, pégamelos y te ayudo a corregir.
