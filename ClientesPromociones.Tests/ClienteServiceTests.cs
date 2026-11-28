using ClientesPromociones.Api.Dtos;
using ClientesPromociones.Api.Services;

namespace ClientesPromociones.Tests;

public class ClienteServiceTests
{
    private readonly FakeClienteRepository _repo = new();
    private readonly ClienteService _service;

    public ClienteServiceTests() => _service = new ClienteService(_repo);

    [Theory]
    [InlineData("", "a@example.com")]
    [InlineData("Maria", "")]
    [InlineData("Maria", "sin-arroba")]
    [InlineData(null, null)]
    public async Task Crear_DatosInvalidos_NoGuarda(string? nombre, string? email)
    {
        var r = await _service.CrearAsync(new CrearClienteDto(nombre, email));

        Assert.Equal(EstadoCreacion.DatosInvalidos, r.Estado);
        Assert.Single(_repo.Clientes);
    }

    [Fact]
    public async Task Crear_EmailRepetido_DevuelveDuplicado()
    {
        var r = await _service.CrearAsync(new CrearClienteDto("Otra Ana", "ana@example.com"));

        Assert.Equal(EstadoCreacion.EmailDuplicado, r.Estado);
        Assert.Single(_repo.Clientes);
    }

    [Fact]
    public async Task Crear_DatosValidos_GuardaSinEspacios()
    {
        var r = await _service.CrearAsync(new CrearClienteDto("  Maria  ", " maria@example.com "));

        Assert.Equal(EstadoCreacion.Creado, r.Estado);
        Assert.Equal("Maria", r.Cliente!.Nombre);
        Assert.Equal("maria@example.com", r.Cliente.Email);
        Assert.Equal(2, _repo.Clientes.Count);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task Listar_PaginacionInvalida_DevuelveNull(int pagina, int tamano)
    {
        Assert.Null(await _service.ListarAsync(null, null, pagina, tamano));
    }
}
