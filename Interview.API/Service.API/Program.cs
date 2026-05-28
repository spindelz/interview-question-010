using Domain.Datas;
using Domain.Helpers.V1_0;
using Domain.Models.SQL;
using Domain.Repositories.Sql;
using Domain.Services.V1_0;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<AutoMapperProfiles>());
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IExamResultRepository, ExamResultRepository>();
builder.Services.AddScoped<IExamService, ExamService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontendDevServer", policy =>
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

SeedMockData(app);

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors("AllowFrontendDevServer");
app.UseHttpsRedirection();
app.MapControllers();
app.Run();

static void SeedMockData(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    EnsureRequiredSchema(dbContext);

    if (dbContext.Questions.Count() == 5)
    {
        return;
    }

    dbContext.Answers.RemoveRange(dbContext.Answers);
    dbContext.Questions.RemoveRange(dbContext.Questions);
    dbContext.ExamResults.RemoveRange(dbContext.ExamResults);
    dbContext.SaveChanges();

    dbContext.Questions.AddRange(
        new Question
        {
            QuestionText = "5 + 3 * 2 มีค่าเท่ากับเท่าใด",
            Answers =
            [
                new() { AnswerText = "11", AnswerOrder = 1, IsCorrect = true },
                new() { AnswerText = "16", AnswerOrder = 2, IsCorrect = false },
                new() { AnswerText = "13", AnswerOrder = 3, IsCorrect = false },
                new() { AnswerText = "21", AnswerOrder = 4, IsCorrect = false },
            ]
        },
        new Question
        {
            QuestionText = "ภาษาโปรแกรมใดได้รับความนิยมสูงสุดในปี 2023 สำหรับ Web Development",
            Answers =
            [
                new() { AnswerText = "Python", AnswerOrder = 1, IsCorrect = false },
                new() { AnswerText = "JavaScript", AnswerOrder = 2, IsCorrect = true },
                new() { AnswerText = "Java", AnswerOrder = 3, IsCorrect = false },
                new() { AnswerText = "C++", AnswerOrder = 4, IsCorrect = false },
            ]
        },
        new Question
        {
            QuestionText = "จังหวัดใดอยู่ใต้สุดของประเทศไทย",
            Answers =
            [
                new() { AnswerText = "ยะลา", AnswerOrder = 1, IsCorrect = true },
                new() { AnswerText = "นราธิวาส", AnswerOrder = 2, IsCorrect = false },
                new() { AnswerText = "ปัตตานี", AnswerOrder = 3, IsCorrect = false },
                new() { AnswerText = "สงขลา", AnswerOrder = 4, IsCorrect = false },
            ]
        },
        new Question
        {
            QuestionText = "ใครเป็นผู้คิดค้นทฤษฎีสัมพัทธภาพ",
            Answers =
            [
                new() { AnswerText = "Isaac Newton", AnswerOrder = 1, IsCorrect = false },
                new() { AnswerText = "Albert Einstein", AnswerOrder = 2, IsCorrect = true },
                new() { AnswerText = "Galileo Galilei", AnswerOrder = 3, IsCorrect = false },
                new() { AnswerText = "Nikola Tesla", AnswerOrder = 4, IsCorrect = false },
            ]
        },
        new Question
        {
            QuestionText = "แม่น้ำสายที่ยาวที่สุดในโลกคือแม่น้ำสายใด",
            Answers =
            [
                new() { AnswerText = "Amazon", AnswerOrder = 1, IsCorrect = false },
                new() { AnswerText = "Nile", AnswerOrder = 2, IsCorrect = true },
                new() { AnswerText = "Mississippi", AnswerOrder = 3, IsCorrect = false },
                new() { AnswerText = "Yangtze", AnswerOrder = 4, IsCorrect = false },
            ]
        }
    );

    dbContext.ExamResults.AddRange(
        new ExamResult { UserName = "สมชาย", Score = 5, TotalQuestions = 5, CreatedAt = DateTime.UtcNow.AddDays(-2) },
        new ExamResult { UserName = "สมหญิง", Score = 4, TotalQuestions = 5, CreatedAt = DateTime.UtcNow.AddDays(-1) },
        new ExamResult { UserName = "มานะ", Score = 3, TotalQuestions = 5, CreatedAt = DateTime.UtcNow.AddHours(-5) },
        new ExamResult { UserName = "ปิติ", Score = 5, TotalQuestions = 5, CreatedAt = DateTime.UtcNow.AddMinutes(-30) },
        new ExamResult { UserName = "ชูใจ", Score = 2, TotalQuestions = 5, CreatedAt = DateTime.UtcNow.AddMinutes(-10) }
    );

    dbContext.SaveChanges();
}

static void EnsureRequiredSchema(AppDbContext dbContext)
{
    dbContext.Database.ExecuteSqlRaw(
        """
        IF OBJECT_ID(N'dbo.Questions', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[Questions]
            (
                [Id] INT IDENTITY(1,1) NOT NULL,
                [QuestionText] NVARCHAR(500) NOT NULL,
                CONSTRAINT [PK_Questions] PRIMARY KEY ([Id])
            );
        END

        IF OBJECT_ID(N'dbo.Answers', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[Answers]
            (
                [Id] INT IDENTITY(1,1) NOT NULL,
                [QuestionId] INT NOT NULL,
                [AnswerText] NVARCHAR(500) NOT NULL,
                [AnswerOrder] INT NOT NULL,
                [IsCorrect] BIT NOT NULL CONSTRAINT [DF_Answers_IsCorrect] DEFAULT(0),
                CONSTRAINT [PK_Answers] PRIMARY KEY ([Id]),
                CONSTRAINT [FK_Answers_Questions_QuestionId]
                    FOREIGN KEY ([QuestionId]) REFERENCES [dbo].[Questions]([Id]) ON DELETE CASCADE
            );

            CREATE INDEX [IX_Answers_QuestionId] ON [dbo].[Answers]([QuestionId]);
        END

        IF OBJECT_ID(N'dbo.ExamResults', N'U') IS NULL
        BEGIN
            CREATE TABLE [dbo].[ExamResults]
            (
                [Id] INT IDENTITY(1,1) NOT NULL,
                [UserName] NVARCHAR(200) NOT NULL,
                [Score] INT NOT NULL,
                [TotalQuestions] INT NOT NULL,
                [CreatedAt] DATETIME2 NOT NULL CONSTRAINT [DF_ExamResults_CreatedAt] DEFAULT(GETUTCDATE()),
                CONSTRAINT [PK_ExamResults] PRIMARY KEY ([Id])
            );
        END

        IF OBJECT_ID(N'dbo.Answers', N'U') IS NOT NULL
           AND COL_LENGTH('dbo.Answers', 'IsCorrect') IS NULL
        BEGIN
            ALTER TABLE [dbo].[Answers]
            ADD [IsCorrect] bit NOT NULL
                CONSTRAINT [DF_Answers_IsCorrect] DEFAULT(0);
        END
        """);
}
