using System.Data;
using System.Text;
using Dapper;
using GestionProfesoral.Api.Atributos;
using GestionProfesoral.Api.Middleware;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

// Punto de entrada de la API.
// Artículo 3: este archivo es el ÚNICO que conoce las clases concretas;
// todo lo demás (controladores, servicios, repositorios) trabaja con interfaces.
var builder = WebApplication.CreateBuilder(args);

// ---------- Infraestructura del framework ----------
builder.Services.AddControllers();              // registra los controladores (el JSON sale en camelCase por defecto)
builder.Services.AddEndpointsApiExplorer();     // expone los metadatos que Swagger necesita
builder.Services.AddSwaggerGen();               // genera la documentación interactiva en /swagger

// ---------- Registro de las capas: interfaz → implementación ----------
// Fábrica de conexiones: sin estado, así que una sola instancia para toda la app.
builder.Services.AddSingleton<SqlConnectionFactory>();
// Repositorio y servicio: uno por petición HTTP (scoped), como manda el 3_plan.md.
builder.Services.AddScoped<IRepositorioPrograma, ProgramaRepositorio>();
builder.Services.AddScoped<IServicioPrograma, ProgramaServicio>();

// Historia 5 — `area_conocimiento`, el primer recurso del paso 1: nace con el
// molde aprobado en la compuerta (D-v1-12), mismo patrón que `programa`.
builder.Services.AddScoped<IRepositorioArea, AreaRepositorio>();
builder.Services.AddScoped<IServicioArea, AreaServicio>();

// Historia 6 — `termino_clave`: mismo molde (D-v1-12). Aquí la clave natural
// es texto libre con espacios (va codificado en la URL), no un código del
// catálogo.
builder.Services.AddScoped<IRepositorioTermino, TerminoRepositorio>();
builder.Services.AddScoped<IServicioTermino, TerminoServicio>();

// Historia 7 — `linea_investigacion`: mismo molde (D-v1-12). El id es
// INT IDENTITY (lo asigna la BD al hacer el INSERT, C2): sin clave natural
// del cliente este recurso no tiene 409.
builder.Services.AddScoped<IRepositorioLinea, LineaRepositorio>();
builder.Services.AddScoped<IServicioLinea, LineaServicio>();

// Historia 4 — `red`: CIERRE de los 5 recursos del paso 1, mismo molde
// (D-v1-12). `idr` es INT IDENTITY (lo asigna la BD, sin 409) y `url` es
// OPCIONAL (null en el 201 — Historia 4).
builder.Services.AddScoped<IRepositorioRed, RedRepositorio>();
builder.Services.AddScoped<IServicioRed, RedServicio>();


// Persona A — Docente, vinculaciones y intereses futuros (v2)
builder.Services.AddScoped<IRepositorioDocente, DocenteRepositorio>();
builder.Services.AddScoped<IServicioDocente, DocenteServicio>();
builder.Services.AddScoped<IRepositorioVinculacionDocente, VinculacionDocenteRepositorio>();
builder.Services.AddScoped<IServicioVinculacionDocente, VinculacionDocenteServicio>();
builder.Services.AddScoped<IRepositorioInteresFuturo, InteresFuturoRepositorio>();
builder.Services.AddScoped<IServicioInteresFuturo, InteresFuturoServicio>();

// Persona A v2 — evaluaciones, reconocimientos, experiencias, red_docente
builder.Services.AddScoped<IRepositorioEvaluacionDocente, EvaluacionDocenteRepositorio>();
builder.Services.AddScoped<IServicioEvaluacionDocente, EvaluacionDocenteServicio>();
builder.Services.AddScoped<IRepositorioReconocimiento, ReconocimientoRepositorio>();
builder.Services.AddScoped<IServicioReconocimiento, ReconocimientoServicio>();
builder.Services.AddScoped<IRepositorioExperiencia, ExperienciaRepositorio>();
builder.Services.AddScoped<IServicioExperiencia, ExperienciaServicio>();
builder.Services.AddScoped<IRepositorioRedDocente, RedDocenteRepositorio>();
builder.Services.AddScoped<IServicioRedDocente, RedDocenteServicio>();




// `estudios_realizados`: maestro de apoyo_profesoral, beca y estudio_ac.
builder.Services.AddScoped<IEstudioRealizadoRepositorio, EstudioRealizadoRepositorio>();
builder.Services.AddScoped<IEstudioRealizadoServicio, EstudioRealizadoServicio>();

// Uno a uno con estudios_realizados (clave: estudios).
builder.Services.AddScoped<IApoyoProfesoralRepositorio, ApoyoProfesoralRepositorio>();
builder.Services.AddScoped<IApoyoProfesoralServicio, ApoyoProfesoralServicio>();
builder.Services.AddScoped<IBecaRepositorio, BecaRepositorio>();
builder.Services.AddScoped<IBecaServicio, BecaServicio>();

// Tabla puente sin atributos (solo GET/POST/DELETE).
builder.Services.AddScoped<IEstudioAcRepositorio, EstudioAcRepositorio>();
builder.Services.AddScoped<IEstudioAcServicio, EstudioAcServicio>();

// Opciones para desplegables: reutiliza los listados existentes, sin SP nuevos.
builder.Services.AddScoped<IOpcionesServicio, OpcionesServicio>();

// v3 — control de acceso: login, token, sesión y autorización.
builder.Services.AddScoped<IAutenticacionRepositorio, AutenticacionRepositorio>();
builder.Services.AddScoped<IAutenticacionServicio, AutenticacionServicio>();
builder.Services.AddScoped<IAccesoRepositorio, AccesoRepositorio>();
builder.Services.AddScoped<IAccesoServicio, AccesoServicio>();

// v3 - administracion de usuarios y roles.
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<IUsuarioServicio, UsuarioServicio>();
builder.Services.AddScoped<IRolRepositorio, RolRepositorio>();
builder.Services.AddScoped<IRolServicio, RolServicio>();

// Configuración y emisión del JWT: la clave llega por entorno (JWT_CLAVE).
string? claveJwt = builder.Configuration["JWT_CLAVE"] ?? Environment.GetEnvironmentVariable("JWT_CLAVE");
if (string.IsNullOrWhiteSpace(claveJwt) || claveJwt.Length < 32)
{
    throw new InvalidOperationException(
        "Falta JWT_CLAVE o tiene menos de 32 caracteres. " +
        "Configúrala en la variable de entorno JWT_CLAVE (ver .env.example).");
}
var configuracionJwt = new ConfiguracionJwt { Clave = claveJwt };
builder.Services.AddSingleton(configuracionJwt);
builder.Services.AddSingleton<ITokenServicio, TokenServicio>();


// ---------- CORS ----------
// El frontend (React en el puerto 8034) llama a la API desde el navegador;
// sin este permiso, el navegador bloquearía la petición por política de mismo origen.
string origenFrontend = builder.Configuration["OrigenFrontend"] ?? "http://localhost:8034";
builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("Frontend", politica => politica
        .WithOrigins(origenFrontend)   // solo ese origen, ni más ni menos
        .AllowAnyHeader()              // acepta Content-Type, etc.
        .AllowAnyMethod());            // acepta GET, POST, PUT, PATCH, DELETE
});

// ---------- Dapper + DateOnly ----------
// Dapper (v2.1.35) trae soporte para DateTime pero NO para System.DateOnly:
// sin más, falla al pasar fechaInicio/fechaCierre como @parametros
// ("The member FechaCierre of type System.DateOnly cannot be used as a
// parameter value"). Registramos un type handler que le enseña la conversión
// DateOnly ↔ DATE en ambos sentidos (escribir el parámetro y leer la fila).
// Vive en este archivo porque el Artículo 3 dice que solo Program.cs conoce
// clases concretas — el resto del código sigue trabajando con DateOnly a
// secas, sin saber de la conversión.
SqlMapper.AddTypeHandler(new ManejadorFechaOnly());

// ---------- Body inválido de la petición → 422 ----------
// Si el JSON no se pudo leer (malformado, campo con tipo incorrecto o body ausente),
// el framework marca el ModelState como inválido y responde 400 con ProblemDetails.
// Aquí rediseñamos esa respuesta para cumplir el contrato: 422 con {error, detalles}.
builder.Services.Configure<ApiBehaviorOptions>(opciones =>
{
    opciones.InvalidModelStateResponseFactory = contexto =>
    {
        var detalles = new List<DetalleValidacion>();

        // Recorremos cada error que el framework encontró al leer el body
        foreach (var elemento in contexto.ModelState)
        {
            var errores = elemento.Value?.Errors;
            if (errores is null || errores.Count == 0)
            {
                continue;   // la entrada existe pero no trae errores reales: no hay nada que reportar
            }

            foreach (var error in errores)
            {
                // Las claves llegan como "peticion.campo" (un campo del JSON)
                // o solo "peticion" (el cuerpo completo no se pudo leer).
                bool esElCuerpoCompleto = !elemento.Key.Contains('.');
                string campo = esElCuerpoCompleto ? "cuerpo" : elemento.Key.Split('.').Last();
                string mensaje = esElCuerpoCompleto
                    ? "El cuerpo de la petición debe ser un JSON válido."
                    : $"El campo {campo} no tiene un valor válido.";

                detalles.Add(new DetalleValidacion(campo, mensaje));
            }
        }

        // Sin "mensaje" a propósito: el 6_contracts.md define el 422 como {error, detalles}
        return new ObjectResult(new ErrorResponse { Error = "validacion", Detalles = detalles })
        {
            StatusCode = StatusCodes.Status422UnprocessableEntity
        };
    };
});

// ---------- Autenticación JWT (v3) ----------
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = configuracionJwt.Emisor,
            ValidateAudience = true,
            ValidAudience = configuracionJwt.Audiencia,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuracionJwt.Clave)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Resolvemos la fábrica de conexiones YA, en el arranque: si falta la cadena de
// conexión, el programa se detiene aquí con un mensaje claro en consola, en vez
// de fallar con un 500 genérico en la primera petición.
_ = app.Services.GetRequiredService<SqlConnectionFactory>();

// Primera pieza de la tubería: cualquier excepción que suba desde un controlador
// se traduce aquí a su código HTTP con el sobre de errores (Artículo 9).
app.UseMiddleware<ManejadorErroresMiddleware>();

// C12: rechaza `activo`/`totalEstudios` en cualquier body antes del binding.
app.UseMiddleware<CamposSoloLecturaMiddleware>();

// Swagger siempre disponible: es un proyecto de aula que se sustenta proyectándolo.
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("Frontend");    // el frontend tiene permiso; cualquier otro origen, no

// v3: autenticación y autorización. El middleware de acceso va DESPUÉS de
// la autenticación, para que contexto.User ya esté poblado.
app.UseAuthentication();
app.UseMiddleware<ControlAccesoMiddleware>();

app.MapControllers();

// Diagnóstico en la raíz "/" (Artículo 9 de la constitución).
app.MapGet("/", () => Results.Json(new
{
    servicio = "API Gestión Profesoral",
    version = "v3",
    documentacion = "/swagger"
}));

// v3: validación de arranque — todo controlador bajo /api/ debe declarar
// acceso. Si falta uno, la API no inicia (criterio 6 + deny by default).
ValidarDeclaracionDeAcceso();

app.Run();

// Valida, por reflexión, que cada acción HTTP de cada controlador declare
// [RequierePermiso], [SoloAutenticado] o [AllowAnonymous]. Sin declaración,
// la API se detiene aquí con un mensaje claro.
void ValidarDeclaracionDeAcceso()
{
    var ensamblado = typeof(Program).Assembly;
    var controladores = ensamblado.GetTypes()
        .Where(t => t.IsClass && !t.IsAbstract
                    && t.Name.EndsWith("Controller", StringComparison.Ordinal)
                    && typeof(ControllerBase).IsAssignableFrom(t));

    foreach (var controlador in controladores)
    {
        var metodos = controlador.GetMethods(
            System.Reflection.BindingFlags.Public
            | System.Reflection.BindingFlags.Instance
            | System.Reflection.BindingFlags.DeclaredOnly);

        foreach (var metodo in metodos)
        {
            if (metodo.IsSpecialName)
            {
                continue;
            }

            bool esAccion = metodo.GetCustomAttributes(true).Any(a =>
                a.GetType().Name.StartsWith("Http", StringComparison.Ordinal)
                && a.GetType().Name.EndsWith("Attribute", StringComparison.Ordinal));

            if (!esAccion)
            {
                continue;
            }

            bool tieneEnMetodo = metodo.GetCustomAttributes(true).Any(a =>
                a is RequierePermisoAttribute
                || a is SoloAutenticadoAttribute
                || a.GetType() == typeof(Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute));

            bool tieneEnClase = controlador.GetCustomAttributes(true).Any(a =>
                a is RequierePermisoAttribute
                || a is SoloAutenticadoAttribute
                || a.GetType() == typeof(Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute));

            if (!tieneEnMetodo && !tieneEnClase)
            {
                throw new InvalidOperationException(
                    $"El controlador {controlador.Name}.{metodo.Name} no declara " +
                    "[RequierePermiso], [SoloAutenticado] ni [AllowAnonymous].");
            }
        }
    }
}


// Manejador DateOnly de Dapper — declarado DESPUÉS de app.Run() porque en
// un archivo con sentencias de nivel superior los tipos van al final.
//
// Dos direcciones, dos métodos:
//   SetValue → lo que se ESCRIBE en la BD (DateOnly → DateTime, que Sí
//              entiende el proveedor SQL como parámetro de tipo DATE).
//   Parse    → lo que se LEE de la BD (la fila viene como DateTime y se
//              convierte de vuelta a DateOnly antes de tocar el modelo).

public sealed class ManejadorFechaOnly : SqlMapper.TypeHandler<DateOnly>
{
    // DateOnly no tiene hora: la conversión usa la medianoche, y con eso
    // el motor guarda únicamente la parte de fecha en la columna DATE.
    public override void SetValue(IDbDataParameter parametro, DateOnly valor)
    {
        parametro.Value = valor.ToDateTime(TimeOnly.MinValue);
    }

    // La BD puede devolver DateTime (columna DATE/DATETIME) o DateTimeOffset:
    // ambas se reducen a su fecha. Cualquier otro tipo es un error de mapeo
    // y se denuncia en vez de guardar un valor inventado.
    public override DateOnly Parse(object valor)
    {
        return valor switch
        {
            DateTime fecha        => DateOnly.FromDateTime(fecha),
            DateTimeOffset fechaHora => DateOnly.FromDateTime(fechaHora.DateTime),
            _ => throw new NotSupportedException(
                $"DateOnly no sabe interpretar {valor.GetType().Name}.")
        };
    }
}
