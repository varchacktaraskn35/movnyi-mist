using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovnyiMist.Api.Data;
using MovnyiMist.Api.Models;

namespace MovnyiMist.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/dictionary")]
public class DictionaryController(AppDbContext db) : ControllerBase
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        var items = await db.UserDictionaryItems
            .AsNoTracking()
            .Where(x => x.UserId == UserId)
            .OrderByDescending(x => x.AddedAtUtc)
            .Select(x => new
            {
                x.LearningItemId,
                x.LearningItem.UkrainianText,
                x.LearningItem.EnglishTranslation,
                Situation = x.LearningItem.Situation.Title,
                x.AddedAtUtc
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost("{learningItemId:int}")]
    public async Task<IActionResult> Add(int learningItemId)
    {
        if (!await db.LearningItems.AnyAsync(x => x.Id == learningItemId))
            return NotFound(new { error = "Навчальну одиницю не знайдено." });

        if (await db.UserDictionaryItems.AnyAsync(x => x.UserId == UserId && x.LearningItemId == learningItemId))
            return Conflict(new { error = "Ця навчальна одиниця вже є в словнику." });

        db.UserDictionaryItems.Add(new UserDictionaryItem
        {
            UserId = UserId,
            LearningItemId = learningItemId,
            AddedAtUtc = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        return Created($"/api/dictionary/{learningItemId}", new { learningItemId });
    }

    [HttpDelete("{learningItemId:int}")]
    public async Task<IActionResult> Delete(int learningItemId)
    {
        var item = await db.UserDictionaryItems.FindAsync(UserId, learningItemId);
        if (item is null)
            return NotFound();

        db.UserDictionaryItems.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
