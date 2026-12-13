using MovnyiMist.Api.Models;
using MovnyiMist.Api.Services;

namespace MovnyiMist.Tests;

// Модульні тести «чистої» функції підрахунку балу: без БД і HTTP, за шаблоном AAA.
public class TestScoringServiceTests
{
    private static Test CreateTest(params (int Id, string Correct)[] questions) => new()
    {
        Id = 1,
        Title = "Тест: У кав'ярні",
        Questions = questions.Select(q => new Question { Id = q.Id, CorrectAnswer = q.Correct }).ToList()
    };

    [Fact]
    public void Score_AllAnswersCorrect_Returns100Percent()
    {
        // Arrange
        var test = CreateTest((1, "Рахунок, будь ласка."), (2, "Я хотів би замовити каву."));
        var submitted = new Dictionary<int, string>
        {
            [1] = "Рахунок, будь ласка.",
            [2] = "я хотів би замовити каву." // регістр не має значення
        };
        var attempt = new TestAttempt();
        var service = new TestScoringService();

        // Act
        var result = service.Score(test, submitted, attempt);

        // Assert
        Assert.Equal(2, result.Correct);
        Assert.Equal(100m, result.ScorePercent);
        Assert.Empty(result.IncorrectQuestionIds);
        Assert.Equal(100m, attempt.ScorePercent);
        Assert.All(attempt.Answers, a => Assert.True(a.IsCorrect));
    }

    [Fact]
    public void Score_WrongAndMissingAnswers_MarksThemIncorrect()
    {
        // Arrange
        var test = CreateTest((1, "Так"), (2, "Ні"), (3, "Дякую"));
        var submitted = new Dictionary<int, string> { [1] = "Так", [2] = "Так" }; // на питання 3 відповіді немає
        var attempt = new TestAttempt();
        var service = new TestScoringService();

        // Act
        var result = service.Score(test, submitted, attempt);

        // Assert
        Assert.Equal(1, result.Correct);
        Assert.Equal(3, result.Total);
        Assert.Equal(33.33m, result.ScorePercent);
        Assert.Equal(new[] { 2, 3 }, result.IncorrectQuestionIds);
        Assert.Equal(string.Empty, attempt.Answers.Single(a => a.QuestionId == 3).SubmittedAnswer);
    }

    [Fact]
    public void Score_TestWithoutQuestions_ReturnsZeroWithoutDivisionByZero()
    {
        // Arrange
        var test = CreateTest();
        var service = new TestScoringService();

        // Act
        var result = service.Score(test, new Dictionary<int, string>(), new TestAttempt());

        // Assert
        Assert.Equal(0, result.Total);
        Assert.Equal(0m, result.ScorePercent);
    }
}
