using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Models.SQL;

[Table("ExamResults")]
public class ExamResult
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Score { get; set; }
    public int TotalQuestions { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
