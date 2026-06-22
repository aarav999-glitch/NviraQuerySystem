using System.Text.RegularExpressions;

namespace NaviraQuerySystem.Services;

public class IntentRouterService
{
    private readonly OllamaService _ollamaService;

    public IntentRouterService(OllamaService ollamaService)
    {
        _ollamaService = ollamaService;
    }

    public async Task<string> DetectIntent(string question)
    {
        try
        {
           return await _ollamaService.DetectIntent(question);
        }
        catch
        {
            // Fallback to rule-based logic if Ollama fails

            question = question.ToLower();

            if (
                question.Contains("pnl") ||
                question.Contains("profit") ||
                question.Contains("loss") ||
                question.Contains("earning")
            )
                return "pnl";

            if (
                question.Contains("position") ||
                question.Contains("holding") ||
                question.Contains("portfolio")
            )
                return "position";

            if (
                question.Contains("trade") ||
                question.Contains("trades")
            )
                return "tradecount";

            if (question.Contains("margin"))
                return "margin";

            if (
                question.Contains("ledger") ||
                question.Contains("balance") ||
                question.Contains("account balance")
            )
                return "ledger";

            return "unknown";
        }
    }

    public string ExtractClientCode(string question)
    {
        Match match =
            Regex.Match(question.ToUpper(), @"CC\d+");

        return match.Success
            ? match.Value
            : "";
    }
}