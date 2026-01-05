using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SYSCH.Application.Data;

namespace SYSCH.Infrastructure.Context;

public class SqlDbConnection(IConfiguration _configuration) : ISqlDbConnection
{
    public IDbConnection GetDbConnection()
    {
        var ConnectionString = _configuration.GetConnectionString("SQL") ?? throw new Exception("");

        var _connection = new SqlConnection(ConnectionString);

        if (_connection.State != ConnectionState.Open)
        {
            _connection.Open();
        }

        return _connection;
    }
}
