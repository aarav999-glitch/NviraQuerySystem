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

    public QueryController(
        DatabaseService databaseService,
        IntentRouterService router)
    {
        _databaseService = databaseService;
        _router = router;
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
            _router.DetectIntent(question);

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
                result = "Intent not recognized";
                break;
        }

        return Ok(result);
    }
}