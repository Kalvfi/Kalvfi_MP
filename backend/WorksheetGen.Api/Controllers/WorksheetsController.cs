using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorksheetGen.Api.Data;
using WorksheetGen.Api.Dtos.Worksheets;
using WorksheetGen.Api.Mappings;
using WorksheetGen.Api.Models;
using WorksheetGen.Api.Services;

namespace WorksheetGen.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorksheetsController(AppDbContext db, ICurrentUser currentUser) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<WorksheetSummaryResponse>>> GetMine(
            CancellationToken ct
        )
        {
            List<WorksheetSummaryResponse> items = await db
                .Worksheets.Where(w => w.OwnerId == currentUser.Id)
                .OrderByDescending(w => w.CreatedAt)
                .Select(w => new WorksheetSummaryResponse(
                    w.Id,
                    w.Title,
                    w.Subject,
                    w.GradeLevel,
                    w.IsPublic,
                    w.CreatedAt
                ))
                .ToListAsync(ct);

            return items;
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<WorksheetResponse>> GetById(Guid id, CancellationToken ct)
        {
            Worksheet? worksheet = await db
                .Worksheets.AsNoTracking()
                .FirstOrDefaultAsync(
                    w => w.Id == id && (w.OwnerId == currentUser.Id || w.IsPublic),
                    ct
                );

            if (worksheet is null)
                return NotFound();

            return WorksheetMappings.ToResponse(worksheet);
        }

        [HttpPost("generate")]
        public async Task<ActionResult<WorksheetResponse>> Generate(
            [FromBody] GenerateWorksheetRequest request,
            [FromServices] IWorksheetGeneratorService generatorService,
            [FromServices] IFileStorageService storage,
            CancellationToken ct
        )
        {
            List<SourceAttachment> attachments = new List<SourceAttachment>();

            if (request.SourceDocumentIds is { Length: > 0 } sourceIds)
            {
                Guid[] distinctIds = sourceIds.Distinct().ToArray();
                Dictionary<Guid, SourceDocument> sourceDocuments = await db
                    .SourceDocuments.AsNoTracking()
                    .Where(d => d.OwnerId == currentUser.Id && distinctIds.Contains(d.Id))
                    .ToDictionaryAsync(d => d.Id, ct);

                if (
                    sourceDocuments.Count != distinctIds.Length
                    || sourceDocuments.Values.Any(d => string.IsNullOrEmpty(d.StorageKey))
                )
                    return NotFound("Source document not found.");

                foreach (Guid sourceId in distinctIds)
                {
                    SourceDocument sourceDoc = sourceDocuments[sourceId];
                    byte[] fileBytes = await storage.ReadAsync(sourceDoc.StorageKey, ct);
                    attachments.Add(
                        new SourceAttachment(sourceDoc.FileName, sourceDoc.ContentType, fileBytes)
                    );
                }
            }

            AiGeneratedWorksheet aiResult = await generatorService.GenerateWorksheetAsync(
                request,
                attachments,
                ct
            );

            CreateWorksheetRequest createRequest = new CreateWorksheetRequest(
                Title: aiResult.Title,
                Subject: aiResult.Subject,
                Topic: aiResult.Topic,
                GradeLevel: aiResult.GradeLevel,
                Questions: aiResult
                    .Questions.Select(
                        (q, index) =>
                            new QuestionRequest(
                                Prompt: q.Prompt,
                                Type: q.Type,
                                Options: q.Options,
                                CorrectAnswer: q.CorrectAnswer,
                                Points: q.Points
                            )
                    )
                    .ToList()
            );

            Worksheet worksheet = createRequest.ToEntity(currentUser.Id);
            db.Worksheets.Add(worksheet);
            await db.SaveChangesAsync(ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = worksheet.Id },
                worksheet.ToResponse()
            );
        }
    }
}
