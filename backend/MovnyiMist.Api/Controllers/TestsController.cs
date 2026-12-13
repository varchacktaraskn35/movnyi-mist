using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovnyiMist.Api.Data;
using MovnyiMist.Api.DTOs;
using MovnyiMist.Api.Extensions;
using MovnyiMist.Api.Models;
using MovnyiMist.Api.Services;

namespace MovnyiMist.Api.Controllers;

[ApiController]
[Route("api/tests")]
public class TestsController(AppDbContext db, TestScoringService scoring) : ControllerBase
{
    [HttpGet("by-situation/{situationId:int}")]
    public async Task<IActionResult> GetBySituation(int situationId)
    {
        var test = await db.Tests
            .AsNoTracking()
            .Where(x => x.SituationId == situationId)
            .Select(x => new
            {
                x.Id,
                x.Title,
                Questions = x.Questions.OrderBy(q => q.Id).Select(q => new
                {
                    q.Id,
                    q.Prompt,
                    q.OptionsJson
                })
            })
            .FirstOrDefaultAsync();

        if (test is null)
            return NotFound(new { error = "Тест для цього модуля ще не створено." });

        var response = new
        {
            test.Id,
            test.Title,
            Questions = test.Questions.Select(q => new
            {
                q.Id,
                q.Prompt,
                Options = JsonSerializer.Deserialize<string[]>(q.OptionsJson) ?? []
            })
        };

        return Ok(response);
    }

    [Authorize]
    [HttpPost("{testId:int}/submit")]
    public async Task<ActionResult<TestResultDto>> Submit(int testId, SubmitTestDto dto)
    {
        var userId = User.GetUserId();
        var test = await db.Tests.Include(x => x.Questions).FirstOrDefaultAsync(x => x.Id == testId);
        if (test is null)
            return NotFound(new { error = "Тест не знайдено." });

        if (dto.Answers.GroupBy(x => x.QuestionId).Any(g => g.Count() > 1))
            return BadRequest(new { error = "На кожне питання можна дати лише одну відповідь." });

        var submitted = dto.Answers.ToDictionary(x => x.QuestionId, x => x.Answer.Trim());
        if (submitted.Keys.Except(test.Questions.Select(x => x.Id)).Any())
            return BadRequest(new { error = "Запит містить відповідь на невідоме питання." });

        var attempt = new TestAttempt
        {
            UserId = userId,
            TestId = testId,
            CompletedAtUtc = DateTime.UtcNow
        };
        var score = scoring.Score(test, submitted, attempt);

        db.TestAttempts.Add(attempt);

        var progress = await db.Progress.FindAsync(userId, test.SituationId);
        if (progress is null)
        {
            progress = new Progress
            {
                UserId = userId,
                SituationId = test.SituationId,
                BestScorePercent = attempt.ScorePercent,
                UpdatedAtUtc = DateTime.UtcNow
            };
            db.Progress.Add(progress);
        }
        else
        {
            progress.BestScorePercent = Math.Max(progress.BestScorePercent, attempt.ScorePercent);
            progress.UpdatedAtUtc = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();

        return Ok(new TestResultDto(attempt.Id, score.ScorePercent, score.Correct, score.Total, score.IncorrectQuestionIds));
    }
}
