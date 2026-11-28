using System.Net;
using System.Net.Http.Json;
using ClientesPromociones.Api.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ClientesPromociones.Tests;

public class ClienteEndpointsTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ClienteEndpointsTests()
    {
        // Se reemplazan el repositorio y la autenticación por versiones falsas
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IClienteRepository>();
                services.AddSingleton<IClienteRepository, FakeClienteRepository>();

                services.AddAuthentication(o =>
                {
                    o.DefaultAuthenticateScheme = "Test";
                    o.DefaultChallengeScheme = "Test";
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", _ => { });
            }));
        _client = _factory.CreateClient();
    }

    [Theory]
    [InlineData("/clientes", HttpStatusCode.OK)]
    [InlineData("/clientes/1", HttpStatusCode.OK)]
    [InlineData("/clientes/999", HttpStatusCode.NotFound)]
    [InlineData("/clientes?tamano=500", HttpStatusCode.BadRequest)]
    public async Task Get_DevuelveCodigoEsperado(string url, HttpStatusCode esperado)
    {
        var respuesta = await _client.GetAsync(url);

        Assert.Equal(esperado, respuesta.StatusCode);
    }

    [Theory]
    [InlineData("Maria", "maria@example.com", HttpStatusCode.Created)]
    [InlineData("Ana", "ana@example.com", HttpStatusCode.Conflict)]
    [InlineData("", "x@example.com", HttpStatusCode.BadRequest)]
    public async Task Post_DevuelveCodigoEsperado(string nombre, string email, HttpStatusCode esperado)
    {
        var respuesta = await _client.PostAsJsonAsync("/clientes", new { nombre, email });

        Assert.Equal(esperado, respuesta.StatusCode);
    }

    [Fact]
    public async Task Get_SinToken_Devuelve401()
    {
        // Aplicación con la autenticación real y sin enviar token
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var respuesta = await client.GetAsync("/clientes");

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }
}