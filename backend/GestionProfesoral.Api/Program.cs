using GestionProfesoral.Api.Middleware;
using GestionProfesoral.Api.Modelos;
using GestionProfesoral.Api.Repositorios;
using GestionProfesoral.Api.Servicios;
using Microsoft.AspNetCore.Mvc;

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

var app = builder.Build();

// Resolvemos la fábrica de conexiones YA, en el arranque: si falta la cadena de
// conexión, el programa se detiene aquí con un mensaje claro en consola, en vez
// de fallar con un 500 genérico en la primera petición.
_ = app.Services.GetRequiredService<SqlConnectionFactory>();

// Primera pieza de la tubería: cualquier excepción que suba desde un controlador
// se traduce aquí a su código HTTP con el sobre de errores (Artículo 9).
app.UseMiddleware<ManejadorErroresMiddleware>();

// Swagger siempre disponible: es un proyecto de aula que se sustenta proyectándolo.
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("Frontend");    // el frontend tiene permiso; cualquier otro origen, no
app.MapControllers();

// Diagnóstico en la raíz "/" (Artículo 9 de la constitución).
app.MapGet("/", () => Results.Json(new
{
    servicio = "API Gestión Profesoral",
    version = "v1",
    documentacion = "/swagger"
}));

app.Run();