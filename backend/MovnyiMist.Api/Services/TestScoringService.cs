using MovnyiMist.Api.Models;

namespace MovnyiMist.Api.Services;

public sealed record TestScore(int Correct, int Total, decimal ScorePercent, IReadOnlyList<int> IncorrectQuestionIds);

/// <summary>
/// Підрахунок результату тесту без звернень до БД: його можна покрити модульними тестами (B-06).
/// </summary>
public class TestScoringService
{
    public TestScore Score(Test test, IReadOnlyDictionary<int, string> submitted, TestAttempt attempt)
    {
        var incorrectIds = new List<int>();
        var correct = 0;

        foreach (var question in test.Questions)
        {
            var value = submitted.TryGetValue(question.Id, out var answer) ? answer : string.Empty;
            var isCorrect = string.Equals(value, question.CorrectAnswer, StringComparison.OrdinalIgnoreCase);
            if (isCorrect) correct++; else incorrectIds.Add(question.Id);

            attempt.Answers.Add(new TestAnswer
            {
                QuestionId = question.Id,
                SubmittedAnswer = value,
                IsCorrect = isCorrect
            });
        }

        var total = test.Questions.Count;
        var percent = total == 0 ? 0 : Math.Round((decimal)correct / total * 100, 2);
        attempt.ScorePercent = percent;
        return new TestScore(correct, total, percent, incorrectIds);
    }
}
