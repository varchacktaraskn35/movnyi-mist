using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovnyiMist.Api.Data;

namespace MovnyiMist.Api.Controllers;

[ApiController]
[Route("api")]
public class LearningController(AppDbContext db) : ControllerBase
{
    [HttpGet("levels")]
    public async Task<IActionResult> GetLevels() => Ok(await db.Levels
        .AsNoTracking()
        .OrderBy(x => x.Id)
        .Select(x => new { x.Id, x.Code, x.Name })
        .ToListAsync());

    [HttpGet("situations")]
    public async Task<IActionResult> GetSituations([FromQuery] string? level = null)
    {
        var query = db.Situations.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(level))
        {
            // OWASP ZAP: level=%00 давав 500 (нульовий байт у запиті до PostgreSQL)
            if (level.Length > 5 || !level.All(char.IsAsciiLetterOrDigit))
                return BadRequest(new { error = "Некоректний код рівня. Приклад: A1." });
            var code = level.Trim().ToUpperInvariant();
            query = query.Where(x => x.Level.Code == code);
        }

        var result = await query
            .OrderBy(x => x.Id)
            .Select(x => new { x.Id, x.Slug, x.Title, x.Description, Level = x.Level.Code })
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("situations/{id:int}/items")]
    public async Task<IActionResult> GetLearningItems(int id)
    {
        var exists = await db.Situations.AnyAsync(x => x.Id == id);
        if (!exists)
            return NotFound(new { error = "Ситуаційний модуль не знайдено." });

        var items = await db.LearningItems
            .AsNoTracking()
            .Where(x => x.SituationId == id)
            .OrderBy(x => x.Id)
            .Select(x => new
            {
                x.Id,
                x.UkrainianText,
                x.EnglishTranslation,
                x.Context,
                x.ExampleResponse
            })
            .ToListAsync();

        return Ok(items);
    }
}
