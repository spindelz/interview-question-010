using Domain.Dtos.Request.V1_0;
using Domain.Services.V1_0;
using Domain.Helpers.V1_0;
using Microsoft.AspNetCore.Mvc;

namespace Service.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ExamController : ControllerBase
{
    private readonly IExamService _examService;

    public ExamController(IExamService examService)
    {
        _examService = examService;
    }

    [HttpGet("questions")]
    public async Task<ApiResponse> GetQuestionsAsync()
    {
        var questionResponses = await _examService.GetExamQuestionsAsync();
        return new ApiResponse(true, StatusCodes.Status200OK, questionResponses);
    }

    [HttpPost("submit")]
    public async Task<ApiResponse> SubmitAsync(SubmitExamRequestDto request)
    {
        var examResult = await _examService.SubmitExamAsync(request);
        return new ApiResponse(true, StatusCodes.Status200OK, examResult);
    }

}
