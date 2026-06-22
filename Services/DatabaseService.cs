using Microsoft.Data.SqlClient;

namespace NaviraQuerySystem.Services;

public class DatabaseService
{
    private readonly IConfiguration _configuration;

    public DatabaseService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<string> GetClientPnL(string clientCode)
    {
        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        using SqlConnection connection =
            new SqlConnection(connectionString);

        await connection.OpenAsync();

        SqlCommand command =
            new SqlCommand(
                "usp_AI_GetClientPnL",
                connection);

        command.CommandType =
            System.Data.CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@ClientCode",
            clientCode);

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return $"Client {reader["ClientCode"]} PnL is {reader["PnL"]}";
        }

        return "No Data Found";
    }

    public async Task<string> GetPosition(string clientCode)
    {
        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        using SqlConnection connection =
            new SqlConnection(connectionString);

        await connection.OpenAsync();

        SqlCommand command =
            new SqlCommand(
                "usp_AI_GetClientPosition",
                connection);

        command.CommandType =
            System.Data.CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@ClientCode",
            clientCode);

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return $"Client {reader["ClientCode"]} holds {reader["Quantity"]} units of {reader["ProductName"]}";
        }

        return "No Data Found";
    }

    public async Task<string> GetTradeCount(string clientCode)
    {
        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        using SqlConnection connection =
            new SqlConnection(connectionString);

        await connection.OpenAsync();

        SqlCommand command =
            new SqlCommand(
                "usp_AI_GetTradeCount",
                connection);

        command.CommandType =
            System.Data.CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@ClientCode",
            clientCode);

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return $"Client {reader["ClientCode"]} executed {reader["TradeCount"]} trades";
        }

        return "No Data Found";
    }

    public async Task<string> GetMarginStatus(string clientCode)
    {
        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        using SqlConnection connection =
            new SqlConnection(connectionString);

        await connection.OpenAsync();

        SqlCommand command =
            new SqlCommand(
                "usp_AI_GetMarginStatus",
                connection);

        command.CommandType =
            System.Data.CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@ClientCode",
            clientCode);

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return $"Client {reader["ClientCode"]} margin status is {reader["Status"]}";
        }

        return "No Data Found";
    }

    public async Task<string> GetLedgerBalance(string clientCode)
    {
        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        using SqlConnection connection =
            new SqlConnection(connectionString);

        await connection.OpenAsync();

        SqlCommand command =
            new SqlCommand(
                "usp_AI_GetLedgerBalance",
                connection);

        command.CommandType =
            System.Data.CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@ClientCode",
            clientCode);

        using SqlDataReader reader =
            await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return $"Client {reader["ClientCode"]} balance is {reader["Balance"]} {reader["CurrencyCode"]}";
        }

        return "No Data Found";
    }
}