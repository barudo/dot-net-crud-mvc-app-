using Microsoft.Data.SqlClient;
using PayTableCrudMvcApp.Models;
using System.Data;

namespace PayTableCrudMvcApp.Repositories;

public class PayTableRepository : IPayTableRepository
{
    private readonly string _connectionString;

    public PayTableRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
    }

    public async Task<IReadOnlyList<PayTable>> GetAllAsync()
    {
        var rows = new List<PayTable>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = CreateStoredProcedureCommand("dbo.PayTable_GetAll", connection);

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            rows.Add(MapPayTable(reader));
        }

        return rows;
    }

    public async Task<PayTable?> GetByIdAsync(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = CreateStoredProcedureCommand("dbo.PayTable_GetById", connection);
        command.Parameters.Add("@PayTableId", SqlDbType.Int).Value = id;

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

        return await reader.ReadAsync() ? MapPayTable(reader) : null;
    }

    public async Task<int> CreateAsync(PayTable payTable)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = CreateStoredProcedureCommand("dbo.PayTable_Insert", connection);
        AddPayTableParameters(command, payTable);

        var idParameter = command.Parameters.Add("@PayTableId", SqlDbType.Int);
        idParameter.Direction = ParameterDirection.Output;

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();

        return (int)idParameter.Value;
    }

    public async Task<bool> UpdateAsync(PayTable payTable)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = CreateStoredProcedureCommand("dbo.PayTable_Update", connection);
        command.Parameters.Add("@PayTableId", SqlDbType.Int).Value = payTable.PayTableId;
        AddPayTableParameters(command, payTable);

        var rowsAffected = command.Parameters.Add("@RowsAffected", SqlDbType.Int);
        rowsAffected.Direction = ParameterDirection.Output;

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();

        return (int)rowsAffected.Value > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = CreateStoredProcedureCommand("dbo.PayTable_Delete", connection);
        command.Parameters.Add("@PayTableId", SqlDbType.Int).Value = id;

        var rowsAffected = command.Parameters.Add("@RowsAffected", SqlDbType.Int);
        rowsAffected.Direction = ParameterDirection.Output;

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();

        return (int)rowsAffected.Value > 0;
    }

    private static SqlCommand CreateStoredProcedureCommand(string procedureName, SqlConnection connection)
    {
        return new SqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
    }

    private static void AddPayTableParameters(SqlCommand command, PayTable payTable)
    {
        command.Parameters.Add("@PayTableCode", SqlDbType.VarChar, 20).Value = payTable.PayTableCode;
        command.Parameters.Add("@StartDate", SqlDbType.Date).Value = payTable.StartDate.Date;
        command.Parameters.Add("@EndDate", SqlDbType.Date).Value = payTable.EndDate.Date;
        command.Parameters.Add("@PayPlan", SqlDbType.VarChar, 10).Value = payTable.PayPlan;
        command.Parameters.Add("@Grade", SqlDbType.VarChar, 10).Value = payTable.Grade;
        command.Parameters.Add("@Step", SqlDbType.VarChar, 10).Value = payTable.Step;
        command.Parameters.Add("@BasicSalary", SqlDbType.Decimal).Value = payTable.BasicSalary;
        command.Parameters["@BasicSalary"].Precision = 18;
        command.Parameters["@BasicSalary"].Scale = 2;
    }

    private static PayTable MapPayTable(SqlDataReader reader)
    {
        return new PayTable
        {
            PayTableId = reader.GetInt32(reader.GetOrdinal("PayTableId")),
            PayTableCode = reader.GetString(reader.GetOrdinal("PayTableCode")),
            StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
            EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate")),
            PayPlan = reader.GetString(reader.GetOrdinal("PayPlan")),
            Grade = reader.GetString(reader.GetOrdinal("Grade")),
            Step = reader.GetString(reader.GetOrdinal("Step")),
            BasicSalary = reader.GetDecimal(reader.GetOrdinal("BasicSalary"))
        };
    }
}
