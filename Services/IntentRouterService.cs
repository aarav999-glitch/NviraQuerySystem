using System.Text.RegularExpressions;

namespace NaviraQuerySystem.Services;

public class IntentRouterService
{
    public string DetectIntent(string question)
    {
        question = question.ToLower();

        if (question.Contains("pnl"))
            return "pnl";

        if (question.Contains("position"))
            return "position";

        if (question.Contains("trade"))
            return "tradecount";

        if (question.Contains("margin"))
            return "margin";

        if (question.Contains("ledger"))
            return "ledger";

        return "unknown";
    }

    public string ExtractClientCode(string question)
    {
        Match match =
            Regex.Match(question, @"CC\d+");

        return match.Success
            ? match.Value
            : "";
    }
}