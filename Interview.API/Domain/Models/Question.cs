
namespace Domain.Models.SQL;
public class Question
{
    public int Id { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}
