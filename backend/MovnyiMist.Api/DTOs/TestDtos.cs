using System.ComponentModel.DataAnnotations;

namespace MovnyiMist.Api.DTOs;

public class SubmitTestDto
{
    [Required, MinLength(1)]
    public List<AnswerDto> Answers { get; set; } = [];
}

public class AnswerDto
{
    [Range(1, int.MaxValue)]
    public int QuestionId { get; set; }

    [Required, MaxLength(500)]
    public string Answer { get; set; } = string.Empty;
}

public record TestResultDto(int AttemptId, decimal ScorePercent, int Correct, int Total, IReadOnlyList<int> IncorrectQuestionIds);
