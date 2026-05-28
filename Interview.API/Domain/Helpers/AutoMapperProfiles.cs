using AutoMapper;
using Domain.Dtos.Response.V1_0;
using Domain.Models.SQL;

namespace Domain.Helpers.V1_0;

public class AutoMapperProfiles : Profile
{
    public AutoMapperProfiles()
    {
        CreateMap<Answer, AnswerResponseDto>();
        CreateMap<Question, QuestionResponseDto>();
    }
}
