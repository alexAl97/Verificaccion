using System.Data;

namespace ClientesPromociones.Api.Data;

public interface IDbConnectionFactory
{
    public IDbConnection Create();
}