using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace NaviraQuerySystem.Services;

public class OllamaService
{
    private readonly HttpClient _httpClient;

    public OllamaService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<string> DetectIntent(string question)
    {
        string q = question.ToLower();

        // Fast rule-based detection first

        if (q.Contains("ledger") ||
            q.Contains("balance") ||
            q.Contains("cash balance") ||
            q.Contains("account balance") ||
            q.Contains("available balance"))
        {
            return "ledger";
        }

        if (q.Contains("margin") ||
            q.Contains("margin call"))
        {
            return "margin";
        }

        if (q.Contains("trade") ||
            q.Contains("trades") ||
            q.Contains("transaction"))
        {
            return "tradecount";
        }

        if (q.Contains("holding") ||
    q.Contains("holdings") ||
    q.Contains("hold") ||
    q.Contains("holds") ||
    q.Contains("stock") ||
    q.Contains("stocks") ||
    q.Contains("portfolio") ||
    q.Contains("position"))
        {
            return "position";
        }

        if (q.Contains("pnl") ||
            q.Contains("profit") ||
            q.Contains("loss"))
        {
            return "pnl";
        }

        // Use Ollama for everything else

        string prompt = $@"
        
You are a financial intent classifier.

Rules:
- profit, earnings, gains, profitability, performance -> pnl
- holdings, portfolio, stocks -> position
- transactions, trades -> tradecount
- margin related questions -> margin
- balance, cash, ledger -> ledger

Return ONLY one word:
pnl
position
tradecount
margin
ledger

Question:
{question}

Answer:
";

        var request = new
        {
            model = "llama3",
            prompt = prompt,
            stream = false
        };

        var json = JsonSerializer.Serialize(request);

        var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json");


        Console.WriteLine("CALLING OLLAMA...");
        var response = await _httpClient.PostAsync(
            "http://localhost:11434/api/generate",
            content);

        response.EnsureSuccessStatusCode();

        var result =
            await response.Content.ReadAsStringAsync();

        using JsonDocument document =
            JsonDocument.Parse(result);

        string aiResponse =
            document.RootElement
                    .GetProperty("response")
                    .GetString()?
                    .Trim()
                    .ToLower() ?? "unknown";

        Console.WriteLine($"Raw AI Response = {aiResponse}");

        if (aiResponse.Contains("trade"))
            return "tradecount";

        if (aiResponse.Contains("position"))
            return "position";

        if (aiResponse.Contains("margin"))
            return "margin";

        if (aiResponse.Contains("ledger"))
            return "ledger";

        if (aiResponse.Contains("pnl") ||
            aiResponse.Contains("profit") ||
            aiResponse.Contains("loss"))
            return "pnl";

        return "unknown";
    }
}