using ClientesPromociones.Api.Dtos;
using ClientesPromociones.Api.Repositories;

namespace ClientesPromociones.Api.Services;

public class ClienteService(IClienteRepository repository) : IClienteService
{
    public async Task<ResultadoCreacion> CrearAsync(CrearClienteDto dto)
    {
        var nombre = dto.Nombre?.Trim();
        var email = dto.Email?.Trim();

        if (string.IsNullOrEmpty(nombre) || nombre.Length > 100 ||
            string.IsNullOrEmpty(email) || email.Length > 150 || !email.Contains('@'))
            return new(EstadoCreacion.DatosInvalidos);

        if (await repository.ExisteEmailAsync(email))
            return new(EstadoCreacion.EmailDuplicado);

        var id = await repository.CrearAsync(nombre, email);
        return new(EstadoCreacion.Creado, new ClienteDto(id, nombre, email, true));
    }

    public async Task<PaginaDto<ClienteDto>?> ListarAsync(string? nombre, bool? activo, int pagina, int tamano)
    {
        if(pagina < 1 || tamano is < 1 or > 100)
            return null;
        return await repository.ListarAsync(nombre?.Trim(), activo, pagina, tamano);
    }

    public Task<ClienteDto?> ObtenerPorIdAsync(int id) => repository.ObtenerPorIdAsync(id);
}