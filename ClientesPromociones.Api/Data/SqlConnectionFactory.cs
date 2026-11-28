using System.Data;
using Microsoft.Data.SqlClient;

namespace ClientesPromociones.Api.Data;

public class SqlConnectionFactory(IConfiguration  config): IDbConnectionFactory{ 
    public IDbConnection Create()=> new SqlConnection(config.GetConnectionString("Default"));
}