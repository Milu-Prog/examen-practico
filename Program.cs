using Microsoft.EntityFrameworkCore;
using BoticaOnlineAPI.Data;
using BoticaOnlineAPI.Repositories;
using BoticaOnlineAPI.Services;
using BoticaOnlineAPI.Helpers;
using BoticaOnlineAPI.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

// crear builder
var builder = WebApplication.CreateBuilder(args);

// Configuration & DB
var configuration = builder.Configuration;
var conn = configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(conn, ServerVersion.AutoDetect(conn)));

// AutoMapper & Controllers
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));
builder.Services.AddControllers().AddNewtonsoftJson();

// Repos & Services DI
builder.Services.AddScoped<IProductoRepositorio, ProductoRepositorio>();
builder.Services.AddScoped<IProductoServicio, ProductoServicio>();

builder.Services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
builder.Services.AddScoped<IClienteServicio, ClienteServicio>();

builder.Services.AddScoped<IPedidoRepositorio, PedidoRepositorio>();
builder.Services.AddScoped<IPedidoServicio, PedidoServicio>();

builder.Services.AddScoped<IRecetaRepositorio, RecetaRepositorio>();
builder.Services.AddScoped<IRecetaServicio, RecetaServicio>();

builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<IUsuarioServicio, UsuarioServicio>();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// JWT Authentication
var jwtSection = configuration.GetSection("JwtSettings");
var secret = jwtSection.GetValue<string>("Secret");
var key = Encoding.ASCII.GetBytes(secret ?? string.Empty);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

// <<< IMPORTANTE >>> Registrar autorización (evita la excepción)
builder.Services.AddAuthorization();

// (Opcional) CORS si tu frontend lo necesita
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocal", p =>
    {
        p.WithOrigins("http://localhost:5173", "http://localhost:5000/swagger/", "http://127.0.0.1:5173")
         .AllowAnyHeader()
         .AllowAnyMethod();
    });
});

var app = builder.Build();

// -------------------- PIPELINE --------------------

// Global error middleware (si existe)
try
{
    // Solo si tienes la clase ErrorHandlingMiddleware implementada
    app.UseMiddleware<ErrorHandlingMiddleware>();
}
catch
{
    // Si no existe, ignoramos para no romper la app.
}

// Swagger (puedes limitarlo a Development si lo deseas)
app.UseSwagger();
app.UseSwaggerUI();

// Habilitar CORS (si lo registraste)
app.UseCors("AllowLocal");

// Servir archivos estáticos desde wwwroot (index.html, css, js). Debe ir *antes* de MapControllers
app.UseDefaultFiles(); // sirve index.html por defecto si existe en wwwroot
app.UseStaticFiles();

// Routing y auth (orden importante)
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Mapear controladores API
app.MapControllers();

// Fallback SPA: cualquier ruta que no sea API devolverá index.html
app.MapFallbackToFile("index.html");

app.Run();
