using Microsoft.AspNetCore.Identity;

namespace MovnyiMist.Api.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public int? LevelId { get; set; }
    public Level? Level { get; set; }
}

public class Level
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ICollection<Situation> Situations { get; set; } = new List<Situation>();
}

public class Situation
{
    public int Id { get; set; }
    public int LevelId { get; set; }
    public Level Level { get; set; } = null!;
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<LearningItem> LearningItems { get; set; } = new List<LearningItem>();
}

public class LearningItem
{
    public int Id { get; set; }
    public int SituationId { get; set; }
    public Situation Situation { get; set; } = null!;
    public string UkrainianText { get; set; } = string.Empty;
    public string EnglishTranslation { get; set; } = string.Empty;
    public string Context { get; set; } = string.Empty;
    public string ExampleResponse { get; set; } = string.Empty;
}

public class UserDictionaryItem
{
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public int LearningItemId { get; set; }
    public LearningItem LearningItem { get; set; } = null!;
    public DateTime AddedAtUtc { get; set; }
}

public class Test
{
    public int Id { get; set; }
    public int SituationId { get; set; }
    public Situation Situation { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public ICollection<Question> Questions { get; set; } = new List<Question>();
}

public class Question
{
    public int Id { get; set; }
    public int TestId { get; set; }
    public Test Test { get; set; } = null!;
    public string Prompt { get; set; } = string.Empty;
    public string OptionsJson { get; set; } = "[]";
    public string CorrectAnswer { get; set; } = string.Empty;
}

public class TestAttempt
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public int TestId { get; set; }
    public Test Test { get; set; } = null!;
    public decimal ScorePercent { get; set; }
    public DateTime CompletedAtUtc { get; set; }
    public ICollection<TestAnswer> Answers { get; set; } = new List<TestAnswer>();
}

public class TestAnswer
{
    public int Id { get; set; }
    public int TestAttemptId { get; set; }
    public TestAttempt TestAttempt { get; set; } = null!;
    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;
    public string SubmittedAnswer { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
}

public class Progress
{
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
    public int SituationId { get; set; }
    public Situation Situation { get; set; } = null!;
    public decimal BestScorePercent { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
