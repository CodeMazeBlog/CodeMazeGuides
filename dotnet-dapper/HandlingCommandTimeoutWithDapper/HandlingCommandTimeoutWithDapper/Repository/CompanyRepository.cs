using Dapper;
using HandlingCommandTimeoutWithDapper.Context;
using HandlingCommandTimeoutWithDapper.Model;

namespace HandlingCommandTimeoutWithDapper.Repository;

public class CompanyRepository(DapperContext context)
{
    public async Task<Company?> GetCompanyWithTimeoutInConnectionString(Guid id)
    {
        const string query = "SELECT * FROM Company WHERE Id = @Id";

        using var connection = context.CreateConnectionWithCommandTimeout();

        return await connection.QuerySingleOrDefaultAsync<Company>(query, new { id });
    }

    private const int TimeoutInSeconds = 5;

    public async Task<IEnumerable<Company>> GetCompaniesWithTimeoutInQueryMultiple()
    {
        const string query = "SELECT * FROM Company";

        using var connection = context.CreateConnection();
        using var multipleResult = await connection.QueryMultipleAsync(query, commandTimeout: TimeoutInSeconds);

        return await multipleResult.ReadAsync<Company>();
    }

    public async Task<IEnumerable<Company>> GetCompaniesWithSlowQuery()
    {
        const string query = "WAITFOR DELAY '00:00:03'; SELECT * FROM Company";

        using var connection = context.CreateConnection();

        return await connection.QueryAsync<Company>(query, commandTimeout: 1);
    }
}
