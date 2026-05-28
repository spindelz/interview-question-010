using Domain.Datas;
using Domain.Models.SQL;

namespace Domain.Repositories.Sql;
public interface IExamResultRepository
{
    Task<ExamResult> CreateAsync(ExamResult examResult);
}

public class ExamResultRepository : IExamResultRepository
{
    private readonly AppDbContext _context;

    public ExamResultRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ExamResult> CreateAsync(ExamResult examResult)
    {
        _context.ExamResults.Add(examResult);
        await _context.SaveChangesAsync();
        return examResult;
    }
}
