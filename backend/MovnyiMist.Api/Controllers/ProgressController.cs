using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovnyiMist.Api.Data;

namespace MovnyiMist.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/progress")]
public class ProgressController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var progress = await db.Progress
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.SituationId)
            .Select(x => new
            {
                x.SituationId,
                Situation = x.Situation.Title,
                x.BestScorePercent,
                x.UpdatedAtUtc
            })
            .ToListAsync();

        return Ok(progress);
    }
}
