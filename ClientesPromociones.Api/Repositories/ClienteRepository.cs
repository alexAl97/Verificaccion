using System.Data;
using ClientesPromociones.Api.Data;
using ClientesPromociones.Api.Dtos;
using Dapper;

namespace ClientesPromociones.Api.Repositories;

public class ClienteRepository(IDbConnectionFactory factory) : IClienteRepository
{
    public async Task<int> CrearAsync(string nombre, string email)
    {
        using var db = factory.Create(); 
        const string sql = "INSERT INTO Clientes (Nombre,Email) OUTPUT INSERTED.Id VALUES (@nombre,@email)";
        return await db.QuerySingleAsync<int>(sql,new{nombre,email});
    }

    public async Task<bool> ExisteEmailAsync(string mail)
    {
        using var db = factory.Create();
        const string sql = "SELECT  COUNT(1) FROM CLIENTES WHERE EMAIL = @mail";
        return await db.ExecuteScalarAsync<int>(sql,new{mail})>0;
    }

    public async Task<PaginaDto<ClienteDto>> ListarAsync(string? nombre, bool? activo, int pagina, int tamano)
    {
        const string filtro = """ 
        WHERE (@nombre is null or Nombre Like @nombre + N'%')
        AND (@activo is null or Activo = @Activo)
        """;

        const string sql = $""" 
        SELECT COUNT(*) FROM CLIENTES 
        {filtro}

        SELECT Id, Nombre, Email, Activo FROM Clientes
        {filtro}
        ORDER BY Nombre, Id 
        OFFSET @saltar ROWS FETCH NEXT @tamano ROWS ONLY;
        """; 

        long saltar = (long)(pagina - 1)* tamano; 

        using var db = factory.Create();
        
        using var multi = await db.QueryMultipleAsync(sql, new {nombre, activo, saltar, tamano}); 

        var total = await multi.ReadSingleAsync<int>(); 
        var datos = (await multi.ReadAsync<ClienteDto>()).ToList();

        return new(total, pagina, tamano, datos);



    }

    public async Task<ClienteDto> ObtenerPorIdAsync(int id)
    {
        using var db = factory.Create(); 
        const string sql = "SELECT Id, Nombre, Email, Activo  FROM CLIENTES WHERE ID = @id";
        return await db.QuerySingleOrDefaultAsync<ClienteDto>(sql,new {id});

    }
}