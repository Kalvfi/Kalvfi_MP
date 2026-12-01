using WorksheetGen.Api.Models;

namespace WorksheetGen.Api.Dtos.Worksheets
{
    public record GenerateWorksheetRequest(
        string Subject,
        string Topic,
        string GradeLevel,
        Guid[]? SourceDocumentIds,
        int QuestionCount,
        List<QuestionType> QuestionTypes,
        bool IncludeAnswers,
        bool IncludePoints,
        string? AdditionalNotes
    );
}
