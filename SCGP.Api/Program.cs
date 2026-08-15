using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SCGP.Api.Middleware;
using SCGP.Application.Interface.Repository;
using SCGP.Application.Interface.Service;
using SCGP.Application.Mapping;
using SCGP.Application.Service;
using SCGP.Domain.Entities;
using SCGP.Infrastructure.Data;
using SCGP.Infrastructure.Repository;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);


// =========================================
// VARIABLES DE ENTORNO
// =========================================

// Para desarrollo local.
// En Render las variables se configuran desde el Dashboard.
if (builder.Environment.IsDevelopment())
{
    DotNetEnv.Env.Load();
}

builder.Configuration.AddEnvironmentVariables();


var dbHost =
    Environment.GetEnvironmentVariable("DB_HOST");

var dbPort =
    Environment.GetEnvironmentVariable("DB_PORT")
    ?? "5432";

var database =
    Environment.GetEnvironmentVariable("DB_NAME");

var dbUser =
    Environment.GetEnvironmentVariable("DB_USER");

var dbPassword =
    Environment.GetEnvironmentVariable("DB_PASSWORD");


var key =
    Environment.GetEnvironmentVariable("JWT_KEY");

var issuer =
    Environment.GetEnvironmentVariable("JWT_ISSUER");

var audience =
    Environment.GetEnvironmentVariable("JWT_AUDIENCE");



// =========================================
// VALIDAR VARIABLES
// =========================================

if (string.IsNullOrWhiteSpace(dbHost))
    throw new InvalidOperationException(
        "La variable DB_HOST no está configurada.");

if (string.IsNullOrWhiteSpace(database))
    throw new InvalidOperationException(
        "La variable DB_NAME no está configurada.");

if (string.IsNullOrWhiteSpace(dbUser))
    throw new InvalidOperationException(
        "La variable DB_USER no está configurada.");

if (string.IsNullOrWhiteSpace(dbPassword))
    throw new InvalidOperationException(
        "La variable DB_PASSWORD no está configurada.");

if (string.IsNullOrWhiteSpace(key))
    throw new InvalidOperationException(
        "La variable JWT_KEY no está configurada.");

if (string.IsNullOrWhiteSpace(issuer))
    throw new InvalidOperationException(
        "La variable JWT_ISSUER no está configurada.");

if (string.IsNullOrWhiteSpace(audience))
    throw new InvalidOperationException(
        "La variable JWT_AUDIENCE no está configurada.");



// =========================================
// BASE DE DATOS
// =========================================

var esRender =
    !string.IsNullOrWhiteSpace(dbHost) &&
    dbHost.Contains(
        "render.com",
        StringComparison.OrdinalIgnoreCase);


var connectionString =
    $"Host={dbHost};" +
    $"Port={dbPort};" +
    $"Database={database};" +
    $"Username={dbUser};" +
    $"Password={dbPassword};";


if (esRender)
{
    connectionString +=
        "SSL Mode=Require;" +
        "Trust Server Certificate=true;";
}


builder.Services.AddDbContext<ApplicationDbContext>(
    options =>
        options.UseNpgsql(connectionString));



// =========================================
// IDENTITY
// =========================================

builder.Services
    .AddIdentity<Usuario, IdentityRole<int>>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;

        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();



// =========================================
// REPOSITORIOS
// =========================================

builder.Services.AddScoped<
    ICategoriaRepository,
    CategoriaRepository>();

builder.Services.AddScoped<
    ITipoPagoRepository,
    TipoPagoRepository>();

builder.Services.AddScoped<
    IOrigenIngresoRepository,
    OrigenIngresoRepository>();

builder.Services.AddScoped<
    IGastoRepository,
    GastoRepository>();

builder.Services.AddScoped<
    IIngresoRepository,
    IngresoRepository>();

builder.Services.AddScoped<
    IUsuarioRepository,
    UsuarioRepository>();

builder.Services.AddScoped<
    IRefreshTokenRepository,
    RefreshTokenRepository>();



// =========================================
// SERVICIOS
// =========================================

builder.Services.AddScoped<
    ICategoriaService,
    CategoriaService>();

builder.Services.AddScoped<
    ITipoPagoService,
    TipoPagoService>();

builder.Services.AddScoped<
    IOrigenIngresoService,
    OrigenIngresoService>();

builder.Services.AddScoped<
    IGastoService,
    GastoService>();

builder.Services.AddScoped<
    IIngresoService,
    IngresoService>();

builder.Services.AddScoped<
    IUsuarioService,
    UsuarioService>();

builder.Services.AddScoped<
    IAuthService,
    AuthService>();



// =========================================
// JWT
// =========================================

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.SaveToken = true;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.ASCII.GetBytes(key)),

                ValidateIssuer = true,
                ValidateAudience = true,

                RoleClaimType =
                    ClaimTypes.Role,

                ValidIssuer =
                    issuer,

                ValidAudience =
                    audience
            };


        options.Events =
            new JwtBearerEvents
            {
                OnChallenge = async context =>
                {
                    context.HandleResponse();

                    context.Response.StatusCode =
                        StatusCodes.Status401Unauthorized;

                    context.Response.ContentType =
                        "application/json";


                    await context.Response.WriteAsync(
                        JsonSerializer.Serialize(
                            new
                            {
                                status = 401,

                                detail =
                                    "No autenticado. El token es inválido o no fue enviado."
                            }));
                },


                OnForbidden = async context =>
                {
                    context.Response.StatusCode =
                        StatusCodes.Status403Forbidden;

                    context.Response.ContentType =
                        "application/json";


                    await context.Response.WriteAsync(
                        JsonSerializer.Serialize(
                            new
                            {
                                status = 403,

                                detail =
                                    "Acceso denegado. No tiene permisos para acceder a este recurso."
                            }));
                }
            };
    });



// =========================================
// AUTOMAPPER + CONTROLADORES
// =========================================

builder.Services.AddAutoMapper(
    cfg => { },
    typeof(MappingProfile).Assembly);


builder.Services.AddControllers();



// =========================================
// SWAGGER
// =========================================

builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Version = "v1",

            Title = "SCGP API",

            Description = """
                Infraestructura para el Sistema
                de Control de Gastos Personales.

                Módulos:
                - Ingresos
                - Gastos
                - Categorías
                - Orígenes de ingresos
                - Usuarios
                - Seguridad JWT
                """,

            Contact =
                new OpenApiContact
                {
                    Name =
                        "Miguel Quintana",

                    Email =
                        "jqmiguel14@gmail.com"
                }
        });


    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",

            Type =
                SecuritySchemeType.Http,

            Scheme =
                "Bearer",

            BearerFormat =
                "JWT",

            In =
                ParameterLocation.Header,

            Description =
                "Ingrese el token JWT."
        });


    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference =
                        new OpenApiReference
                        {
                            Type =
                                ReferenceType.SecurityScheme,

                            Id =
                                "Bearer"
                        }
                },

                Array.Empty<string>()
            }
        });
});



// =========================================
// CORS
// =========================================

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "FrontendPolicy",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});



// =========================================
// CREAR APP
// =========================================

var app = builder.Build();



// =========================================
// MIGRACIONES AUTOMÁTICAS
// =========================================

using (var scope = app.Services.CreateScope())
{
    var db =
        scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();


    await db.Database.MigrateAsync();
}



// =========================================
// MIDDLEWARE
// =========================================

app.UseMiddleware<ExceptionMiddleware>();



// =========================================
// SWAGGER
// =========================================

app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "SCGP API v1");
});



app.MapGet(
    "/",
    context =>
    {
        context.Response.Redirect(
            "/swagger/index.html");

        return Task.CompletedTask;
    });



// =========================================
// CORS
// =========================================

app.UseCors("FrontendPolicy");



// =========================================
// AUTH
// =========================================

app.UseAuthentication();

app.UseAuthorization();



// =========================================
// CONTROLADORES
// =========================================

app.MapControllers();



// =========================================
// PUERTO
// =========================================

if (app.Environment.IsDevelopment())
{
    app.Run();
}
else
{
    var renderPort =
        Environment.GetEnvironmentVariable("PORT")
        ?? "10000";


    app.Run(
        $"http://0.0.0.0:{renderPort}");
}