using System.Collections.Concurrent;
using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.SqlClient;

namespace Tests;

public record InsertedRow(string CommandText, IReadOnlyDictionary<string, SqlParameter> Parameters);

// Takes the place of SqlConnection: NLog builds the real command, but nothing reaches a server.
public sealed class RecordingDbConnection : DbConnection
{
    public static ConcurrentQueue<InsertedRow> Rows { get; } = new();

    public static ConcurrentQueue<string> ConnectionStrings { get; } = new();

    [AllowNull]
    public override string ConnectionString { get; set; } = "";

    public override string Database => "Recording";

    public override string DataSource => "Recording";

    public override string ServerVersion => "0";

    public override ConnectionState State => ConnectionState.Open;

    public override void Open() => ConnectionStrings.Enqueue(ConnectionString);

    public override void Close()
    {
    }

    public override void ChangeDatabase(string databaseName)
    {
    }

    protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel) => throw new NotSupportedException();

    protected override DbCommand CreateDbCommand() => new RecordingDbCommand();
}

public sealed class RecordingDbCommand : DbCommand
{
    private readonly SqlCommand _command = new();

    [AllowNull]
    public override string CommandText { get; set; } = "";

    public override int CommandTimeout { get; set; }

    public override CommandType CommandType { get; set; }

    public override bool DesignTimeVisible { get; set; }

    public override UpdateRowSource UpdatedRowSource { get; set; }

    protected override DbConnection? DbConnection { get; set; }

    protected override DbTransaction? DbTransaction { get; set; }

    protected override DbParameterCollection DbParameterCollection => _command.Parameters;

    protected override DbParameter CreateDbParameter() => new SqlParameter();

    public override int ExecuteNonQuery()
    {
        var parameters = _command.Parameters.Cast<SqlParameter>().ToDictionary(p => p.ParameterName);
        RecordingDbConnection.Rows.Enqueue(new InsertedRow(CommandText, parameters));

        return 1;
    }

    public override void Cancel()
    {
    }

    public override void Prepare()
    {
    }

    public override object? ExecuteScalar() => throw new NotSupportedException();

    protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior) => throw new NotSupportedException();
}
