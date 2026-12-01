using WorksheetGen.Api.Dtos.Worksheets;

namespace WorksheetGen.Api.Services
{
    public interface IWorksheetGeneratorService
    {
        Task<AiGeneratedWorksheet> GenerateWorksheetAsync(
            GenerateWorksheetRequest request,
            List<SourceAttachment> attachments,
            CancellationToken cancellationToken = default
        );
    }
}
