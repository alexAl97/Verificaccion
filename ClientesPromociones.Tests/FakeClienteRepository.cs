using ClientesPromociones.Api.Dtos;
using ClientesPromociones.Api.Repositories;

namespace ClientesPromociones.Tests;

// Repositorio en memoria: las pruebas no tocan SQL Server
public class FakeClienteRepository : IClienteRepository
{
    public List<ClienteDto> Clientes { get; } =
        [new(1, "Ana Torres", "ana@example.com", true)];

    public Task<PaginaDto<ClienteDto>> ListarAsync(string? nombre, bool? activo, int pagina, int tamano) =>
        Task.FromResult(new PaginaDto<ClienteDto>(Clientes.Count, pagina, tamano, Clientes));

    public Task<ClienteDto?> ObtenerPorIdAsync(int id) =>
        Task.FromResult(Clientes.FirstOrDefault(c => c.Id == id));

    public Task<bool> ExisteEmailAsync(string email) =>
        Task.FromResult(Clientes.Any(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase)));

    public Task<int> CrearAsync(string nombre, string email)
    {
        var id = Clientes.Count + 1;
        Clientes.Add(new(id, nombre, email, true));
        return Task.FromResult(id);
    }
}
