using Microsoft.AspNetCore.Mvc;
using WorksheetGen.Api.Data;
using WorksheetGen.Api.Models;
using WorksheetGen.Api.Services;

namespace WorksheetGen.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SourcesController(
        AppDbContext db,
        ICurrentUser currentUser,
        IFileStorageService storage
    ) : ControllerBase
    {
        private static readonly HashSet<string> AllowedMimeTypes = new(
            StringComparer.OrdinalIgnoreCase
        )
        {
            "application/pdf",
            "text/plain",
            "text/markdown",
            "image/png",
            "image/jpeg",
            "image/webp",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            "application/vnd.oasis.opendocument.text",
            "application/vnd.oasis.opendocument.presentation",
        };

        private const long MaxFileSizeBytes = 15 * 1024 * 1024; // 15 MB

        [HttpPost]
        [RequestSizeLimit(MaxFileSizeBytes)]
        public async Task<IActionResult> Upload(IFormFile file, CancellationToken ct)
        {
            if (file is null || file.Length == 0)
                return BadRequest("No file uploaded.");

            if (!AllowedMimeTypes.Contains(file.ContentType))
                return BadRequest($"Invalid file type: {file.ContentType}");

            await using Stream stream = file.OpenReadStream();
            string storageKey = await storage.StoreAsync(stream, file.FileName, ct);

            SourceDocument doc = new SourceDocument
            {
                FileName = Path.GetFileName(file.FileName),
                ContentType = file.ContentType,
                SizeBytes = file.Length,
                StorageKey = storageKey,
                OwnerId = currentUser.Id,
            };

            db.SourceDocuments.Add(doc);
            await db.SaveChangesAsync(ct);

            return Created(
                $"/api/sources/{doc.Id}",
                new
                {
                    doc.Id,
                    doc.FileName,
                    doc.ContentType,
                    doc.SizeBytes,
                }
            );
        }
    }
}
