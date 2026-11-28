using ClientesPromociones.Api.Dtos;
using ClientesPromociones.Api.Services;

namespace ClientesPromociones.Api.Endpoints;

public static class ClienteEndpoints
{
    public static void MapClienteEndpoints(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/clientes").WithTags("Clientes").RequireAuthorization();;

        grupo.MapGet("/", async (string? nombre, bool? activo, IClienteService service,
            int pagina = 1, int tamano = 10) =>
            await service.ListarAsync(nombre, activo, pagina, tamano) is { } resultado
                ? Results.Ok(resultado)
                : Results.BadRequest("pagina debe ser >= 1 y tamano entre 1 y 100."));

        grupo.MapGet("/{id:int}", async (int id, IClienteService service) =>
            await service.ObtenerPorIdAsync(id) is { } cliente
                ? Results.Ok(cliente)
                : Results.NotFound());

        grupo.MapPost("/", async (CrearClienteDto dto, IClienteService service) =>
        {
            var r = await service.CrearAsync(dto);
            return r.Estado switch
            {
                EstadoCreacion.Creado => Results.Created($"/clientes/{r.Cliente!.Id}", r.Cliente),
                EstadoCreacion.EmailDuplicado => Results.Conflict("El correo ya existe."),
                _ => Results.BadRequest("Datos no válidos.")
            };
        }).RequireAuthorization(politica => politica.RequireRole("Admin"));;
        
    }
}  