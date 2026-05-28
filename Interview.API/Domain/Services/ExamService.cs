using AutoMapper;
using Domain.Dtos.Request.V1_0;
using Domain.Dtos.Response.V1_0;
using Domain.Models.SQL;
using Domain.Repositories.Sql;

namespace Domain.Services.V1_0;
public interface IExamService
{
    Task<IEnumerable<QuestionResponseDto>> GetExamQuestionsAsync();
    Task<ExamResultResponseDto> SubmitExamAsync(SubmitExamRequestDto request);
}
public class ExamService : IExamService
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IExamResultRepository _examResultRepository;
    private readonly IMapper _mapper;

    public ExamService(
        IQuestionRepository questionRepo,
        IExamResultRepository examResultRepo,
        IMapper mapper)
    {
        _questionRepository = questionRepo;
        _examResultRepository = examResultRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<QuestionResponseDto>> GetExamQuestionsAsync()
    {
        var questions = await _questionRepository.GetQuestionsWithAnswersAsync();
        return _mapper.Map<IEnumerable<QuestionResponseDto>>(questions);
    }

    public async Task<ExamResultResponseDto> SubmitExamAsync(SubmitExamRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
        {
            throw new ArgumentException("UserName is required");
        }

        var correctAnswerByQuestionId = (await _questionRepository.GetCorrectAnswersAsync())
            .ToDictionary(answer => answer.QuestionId, answer => answer.Id);

        var totalQuestions = correctAnswerByQuestionId.Count;

        var score = request.Answers
            .Count(answer => correctAnswerByQuestionId.TryGetValue(answer.QuestionId, out var correctAnswerId)
                && correctAnswerId == answer.SelectedAnswerId);

        var examResult = new ExamResult
        {
            UserName = request.UserName.Trim(),
            Score = score,
            TotalQuestions = totalQuestions,
            CreatedAt = DateTime.UtcNow,
        };

        var savedExamResult = await _examResultRepository.CreateAsync(examResult);

        return new ExamResultResponseDto
        {
            Id = savedExamResult.Id,
            UserName = savedExamResult.UserName,
            Score = savedExamResult.Score,
            TotalQuestions = savedExamResult.TotalQuestions,
        };
    }
}
