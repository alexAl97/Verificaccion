using ClientesPromociones.Api.Data;
using ClientesPromociones.Api.Endpoints;
using ClientesPromociones.Api.Middleware;
using ClientesPromociones.Api.Repositories;
using ClientesPromociones.Api.Services;
using Dapper;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Inyección de dependencias
builder.Services.AddOpenApi(options =>
{
    // Agrega el botón Authorize de Swagger
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        };
        document.Security =
        [
            new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            }
        ];
        return Task.CompletedTask;
    });
});
builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "API"));
}

app.MapGet("/health/db", async (IDbConnectionFactory factory) =>
{
    using var conexion = factory.Create();
    var nombre = await conexion.ExecuteScalarAsync<string>("SELECT DB_NAME()");
    return Results.Ok(new { baseDeDatos = nombre });
});

app.MapClienteEndpoints();

app.Run();