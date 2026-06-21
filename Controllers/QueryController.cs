using Microsoft.AspNetCore.Mvc;
using NaviraQuerySystem.Services;
using NaviraQuerySystem.Models;

namespace NaviraQuerySystem.Controllers;

[ApiController]
[Route("api/query")]
public class QueryController : ControllerBase
{
    private readonly DatabaseService _databaseService;
    private readonly IntentRouterService _router;
    private readonly AuditService _auditService;
    private readonly OllamaService _ollamaService;

    public QueryController(
        DatabaseService databaseService,
        IntentRouterService router,
        AuditService auditService,
        OllamaService ollamaService)
    {
        _databaseService = databaseService;
        _router = router;
        _auditService = auditService;
        _ollamaService = ollamaService;
    }

    [HttpGet("pnl/{clientCode}")]
    public async Task<IActionResult> GetPnL(string clientCode)
    {
        var result =
            await _databaseService.GetClientPnL(clientCode);

        return Ok(result);
    }

    [HttpGet("ask")]
    public async Task<IActionResult> Ask(
        [FromQuery] string question)
    {
        var intent =
            await _ollamaService.DetectIntent(question);
            Console.WriteLine($"AI Intent = {intent}");

        var clientCode =
            _router.ExtractClientCode(question);

        string result;

        switch (intent)
        {
            case "pnl":
                result =
                    await _databaseService
                        .GetClientPnL(clientCode);
                break;

            case "position":
                result =
                    await _databaseService
                        .GetPosition(clientCode);
                break;

            case "tradecount":
                result =
                    await _databaseService
                        .GetTradeCount(clientCode);
                break;

            case "margin":
                result =
                    await _databaseService
                        .GetMarginStatus(clientCode);
                break;

            case "ledger":
                result =
                    await _databaseService
                        .GetLedgerBalance(clientCode);
                break;

            default:
                result = $"Intent detected by AI: {intent}";
                break;
        }

        await _auditService.LogQuery(
            question,
            intent,
            clientCode,
            result);

        return Ok(result);
    }
}