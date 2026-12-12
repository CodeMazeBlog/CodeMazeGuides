using Dapper;
using HandlingCommandTimeoutWithDapper.Context;
using HandlingCommandTimeoutWithDapper.Model;

namespace HandlingCommandTimeoutWithDapper.Repository;

public class EmployeeRepository(DapperContext context)
{
    public async Task<IEnumerable<Employee>> GetEmployees()
    {
        const string query = "SELECT * FROM Employee";

        using var connection = context.CreateConnection();

        return await connection.QueryAsync<Employee>(query);
    }
}
