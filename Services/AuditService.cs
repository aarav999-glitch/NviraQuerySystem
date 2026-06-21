using Microsoft.Data.SqlClient;

namespace NaviraQuerySystem.Services;

public class AuditService
{
    private readonly IConfiguration _configuration;

    public AuditService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task LogQuery(
        string question,
        string intent,
        string clientCode,
        string response)
    {
        string connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        using SqlConnection connection =
            new SqlConnection(connectionString);

        await connection.OpenAsync();

        string sql = @"
        INSERT INTO tAIQueryLog
        (
            Question,
            Intent,
            ClientCode,
            Response
        )
        VALUES
        (
            @Question,
            @Intent,
            @ClientCode,
            @Response
        )";

        using SqlCommand command =
            new SqlCommand(sql, connection);

        command.Parameters.AddWithValue("@Question", question);
        command.Parameters.AddWithValue("@Intent", intent);
        command.Parameters.AddWithValue("@ClientCode", clientCode);
        command.Parameters.AddWithValue("@Response", response);

        await command.ExecuteNonQueryAsync();
    }
}