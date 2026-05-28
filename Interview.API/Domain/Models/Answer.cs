using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models.SQL;

[Table("Answers")]
public class Answer
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public string AnswerText { get; set; } = string.Empty;
    public int AnswerOrder { get; set; }
    public bool IsCorrect { get; set; }
    public Question Question { get; set; } = null!;
}
