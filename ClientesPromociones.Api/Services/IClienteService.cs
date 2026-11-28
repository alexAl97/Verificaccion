using ClientesPromociones.Api.Dtos;

namespace ClientesPromociones.Api.Services;
public enum EstadoCreacion
{
    Creado, 
    DatosInvalidos, 
    EmailDuplicado
}

public record ResultadoCreacion(EstadoCreacion Estado, ClienteDto? Cliente = null);

public interface IClienteService
{
    public Task<PaginaDto<ClienteDto>?> ListarAsync (string ? nombre, bool ? activo, int pagina, int tamano); 
    public Task<ClienteDto?> ObtenerPorIdAsync (int id); 
    public Task<ResultadoCreacion> CrearAsync(CrearClienteDto dto);
}