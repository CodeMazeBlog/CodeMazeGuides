using System.Data;
using Microsoft.Data.SqlClient;

namespace HandlingCommandTimeoutWithDapper.Context;

public class DapperContext(IConfiguration configuration)
{
    public IDbConnection CreateConnection()
        => new SqlConnection(configuration.GetConnectionString("SqlConnection"));

    public IDbConnection CreateConnectionWithCommandTimeout()
        => new SqlConnection(configuration.GetConnectionString("SqlConnectionWithTimeout"));

    public IDbConnection CreateMasterConnection()
        => new SqlConnection(configuration.GetConnectionString("SqlMasterConnection"));
}
