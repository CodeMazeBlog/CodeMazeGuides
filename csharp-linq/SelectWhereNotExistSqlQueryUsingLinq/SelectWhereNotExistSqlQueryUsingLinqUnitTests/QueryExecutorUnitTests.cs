using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SelectWhereNotExistSqlQueryUsingLinq;

namespace SelectWhereNotExistSqlQueryUsingLinqUnitTests;

[TestClass]
public class QueryExecutorUnitTests
{
    private EmployeeDbContext _context = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _context = new EmployeeDbContext();

        if (_context.Database.EnsureCreated())
        {
            _context.AddSeedData();
        }
    }

    [TestCleanup]
    public void TestCleanup() => _context.Dispose();

    [TestMethod]
    public void GivenEmployeeWithTasks_WhenCheckingForTasks_ThenReturnTrue()
        => Assert.IsTrue(QueryExecutor.EmployeeHasTasks(_context, 1));

    [TestMethod]
    public void GivenEmployeeWithoutTasks_WhenCheckingForTasks_ThenReturnFalse()
        => Assert.IsFalse(QueryExecutor.EmployeeHasTasks(_context, 4));

    [TestMethod]
    public void GivenEmployeeDbContext_WhenExecuteUsingAnyWithQuerySyntax_ThenReturnUnassignedEmployees()
        => AssertOnlyEve(QueryExecutor.GetUnassignedEmployeesAnyQuerySyntax(_context), "NOT EXISTS");

    [TestMethod]
    public void GivenEmployeeDbContext_WhenExecuteUsingAnyWithMethodSyntax_ThenReturnUnassignedEmployees()
        => AssertOnlyEve(QueryExecutor.GetUnassignedEmployeesAnyMethodSyntax(_context), "NOT EXISTS");

    [TestMethod]
    public void GivenEmployeeDbContext_WhenExecuteUsingJoinWithQuerySyntax_ThenReturnUnassignedEmployees()
        => AssertOnlyEve(QueryExecutor.GetUnassignedEmployeesJoinQuerySyntax(_context), "LEFT JOIN");

    [TestMethod]
    public void GivenEmployeeDbContext_WhenExecuteUsingJoinWithMethodSyntax_ThenReturnUnassignedEmployees()
        => AssertOnlyEve(QueryExecutor.GetUnassignedEmployeesJoinMethodSyntax(_context), "LEFT JOIN");

    [TestMethod]
    public void GivenEmployeeDbContext_WhenExecuteUsingContainsWithQuerySyntax_ThenReturnUnassignedEmployees()
        => AssertOnlyEve(QueryExecutor.GetUnassignedEmployeesContainsQuerySyntax(_context), "NOT IN");

    [TestMethod]
    public void GivenEmployeeDbContext_WhenExecuteUsingContainsWithMethodSyntax_ThenReturnUnassignedEmployees()
        => AssertOnlyEve(QueryExecutor.GetUnassignedEmployeesContainsMethodSyntax(_context), "NOT IN");

    [TestMethod]
    public void GivenEmployeeDbContext_WhenExecuteUsingAllWithQuerySyntax_ThenReturnUnassignedEmployees()
        => AssertOnlyEve(QueryExecutor.GetUnassignedEmployeesAllQuerySyntax(_context), "NOT EXISTS");

    [TestMethod]
    public void GivenEmployeeDbContext_WhenExecuteUsingAllWithMethodSyntax_ThenReturnUnassignedEmployees()
        => AssertOnlyEve(QueryExecutor.GetUnassignedEmployeesAllMethodSyntax(_context), "NOT EXISTS");

    [TestMethod]
    public void GivenListOfIds_WhenExcludingThem_ThenReturnRemainingEmployees()
    {
        var query = QueryExecutor.GetEmployeesNotInList(_context, [1, 2]);

        Assert.Contains("NOT IN", query.ToQueryString());
        CollectionAssert.AreEquivalent(new[] { "Bob", "Eve" }, query.Select(employee => employee.Name).ToArray());
    }

    private static void AssertOnlyEve(IQueryable<Employee> query, string expectedSql)
    {
        Assert.Contains(expectedSql, query.ToQueryString());

        var employee = Assert.ContainsSingle(query.ToList());
        Assert.AreEqual("Eve", employee.Name);
    }
}
