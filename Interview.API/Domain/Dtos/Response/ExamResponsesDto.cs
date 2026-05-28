namespace Domain.Dtos.Response.V1_0;

public class AnswerResponseDto
{
    public int Id { get; set; }
    public string AnswerText { get; set; } = string.Empty;
    public int AnswerOrder { get; set; }
}

public class QuestionResponseDto
{
    public int Id { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public List<AnswerResponseDto> Answers { get; set; } = new();
}

public class ExamResultResponseDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Score { get; set; }
    public int TotalQuestions { get; set; }
}
