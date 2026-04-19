using System.Text;
using MangaCafe.Identidad.API.Middleware;
using MangaCafe.Identidad.Aplicacion.Interfaces;
using MangaCafe.Identidad.Aplicacion.Servicios;
using MangaCafe.Identidad.Dominio.Entidades;
using MangaCafe.Identidad.Dominio.Interfaces;
using MangaCafe.Identidad.Infraestructura.Contexto;
using MangaCafe.Identidad.Infraestructura.Repositorios;
using MangaCafe.Identidad.Infraestructura.Seeder;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<IdentidadDbContexto>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("IdentidadDb")));

// ASP.NET Core Identity
builder.Services.AddIdentity<UsuarioAplicacion, IdentityRole>(opciones =>
{
    opciones.Password.RequireDigit           = true;
    opciones.Password.RequiredLength         = 8;
    opciones.Password.RequireUppercase       = true;
    opciones.Password.RequireNonAlphanumeric = true;
    opciones.User.RequireUniqueEmail         = true;
})
.AddEntityFrameworkStores<IdentidadDbContexto>()
.AddDefaultTokenProviders();

// JWT
var claveJwt = builder.Configuration["Jwt:Clave"]!;
builder.Services.AddAuthentication(opciones =>
{
    opciones.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opciones.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(opciones =>
{
    opciones.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer           = true,
        ValidateAudience         = true,
        ValidateLifetime         = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer              = builder.Configuration["Jwt:Emisor"],
        ValidAudience            = builder.Configuration["Jwt:Audiencia"],
        IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveJwt)),
        ClockSkew                = TimeSpan.Zero,
    };
});

// Seeder
builder.Services.AddScoped<SeederIdentidad>();

// Repositorios
builder.Services.AddScoped<IRefreshTokenRepositorio, RefreshTokenRepositorio>();

// Servicios de aplicación
builder.Services.AddScoped<ITokenServicio, TokenServicio>();
builder.Services.AddScoped<IAuthServicio, AuthServicio>();
builder.Services.AddScoped<IUsuarioServicio, UsuarioServicio>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "MangaCafe - Identidad API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.Http,
        Scheme       = "Bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddCors(opciones =>
    opciones.AddPolicy("FrontEnd", policy =>
        policy.WithOrigins(builder.Configuration["Cors:OrigenFrontEnd"] ?? "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

// Migraciones + seeding al iniciar
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<SeederIdentidad>();
    await seeder.EjecutarAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExcepcionMiddleware>();
app.UseCors("FrontEnd");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
