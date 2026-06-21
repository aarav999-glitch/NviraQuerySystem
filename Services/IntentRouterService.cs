using System.Text.RegularExpressions;

namespace NaviraQuerySystem.Services;

public class IntentRouterService
{
    public string DetectIntent(string question)
    {
        question = question.ToLower();

        // PnL
        if (
            question.Contains("pnl") ||
            question.Contains("profit") ||
            question.Contains("loss") ||
            question.Contains("earning")
        )
            return "pnl";

        // Position
        if (
            question.Contains("position") ||
            question.Contains("holding") ||
            question.Contains("portfolio")
        )
            return "position";

        // Trade Count
        if (
            question.Contains("trade") ||
            question.Contains("trades")
        )
            return "tradecount";

        // Margin
        if (
            question.Contains("margin")
        )
            return "margin";

        // Ledger
        if (
            question.Contains("ledger") ||
            question.Contains("balance") ||
            question.Contains("account balance")
        )
            return "ledger";

        return "unknown";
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