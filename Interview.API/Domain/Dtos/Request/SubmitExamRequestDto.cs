namespace Domain.Dtos.Request.V1_0;

public class SubmitExamRequestDto
{
    public string UserName { get; set; } = string.Empty;
    public List<ExamAnswerDto> Answers { get; set; } = new();
}

public class ExamAnswerDto
{
    public int QuestionId { get; set; }
    public int SelectedAnswerId { get; set; }
}
