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
            return
                $"Client {reader["ClientCode"]} PnL is {reader["PnL"]}";
        }

        return "No Data Found";
    }
    public async Task<string> GetPosition(string clientCode)
{
    return $"Position request for {clientCode}";
}

public async Task<string> GetTradeCount(string clientCode)
{
    return $"Trade count request for {clientCode}";
}

public async Task<string> GetMarginStatus(string clientCode)
{
    return $"Margin status request for {clientCode}";
}

public async Task<string> GetLedgerBalance(string clientCode)
{
    return $"Ledger balance request for {clientCode}";
}
}