using Domain.Datas;
using Domain.Models.SQL;
using Microsoft.EntityFrameworkCore;

namespace Domain.Repositories.Sql;
public interface IQuestionRepository
{
    Task<IEnumerable<Question>> GetQuestionsWithAnswersAsync();
    Task<IEnumerable<Answer>> GetCorrectAnswersAsync();
}

public class QuestionRepository : IQuestionRepository
{
    private readonly AppDbContext _context;

    public QuestionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Question>> GetQuestionsWithAnswersAsync()
    {
       return await _context.Questions
            .Include(q => q.Answers.OrderBy(a => a.AnswerOrder))
            .OrderBy(q => q.Id)
            .ToListAsync();
    }


    public async Task<IEnumerable<Answer>> GetCorrectAnswersAsync()
    {
        return await _context.Answers
            .Where(a => a.IsCorrect)
            .ToListAsync();
    }
}
