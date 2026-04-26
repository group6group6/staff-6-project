using MarketingNotificationService.Services;
using Microsoft.AspNetCore.Mvc;

namespace MarketingNotificationService.Controllers;

[ApiController]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    private readonly LandingPageStatsStore _statsStore;

    public StatsController(LandingPageStatsStore statsStore)
    {
        _statsStore = statsStore;
    }

    [HttpGet("landing-page")]
    public async Task<IActionResult> GetLandingPageStats(CancellationToken cancellationToken)
    {
        var result = await _statsStore.GetStatsAsync(cancellationToken);
        return Ok(result);
    }
}
