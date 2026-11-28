
using ClientesPromociones.Api.Dtos;

namespace ClientesPromociones.Api.Repositories; 

public interface IClienteRepository
{
    public Task<PaginaDto<ClienteDto>> ListarAsync (string ? nombre, bool ? activo, int pagina,  int tamano); 

    public Task<ClienteDto> ObtenerPorIdAsync(int id); 

    public Task<bool> ExisteEmailAsync(string mail);

    public Task<int> CrearAsync(string nombre, string email);
}