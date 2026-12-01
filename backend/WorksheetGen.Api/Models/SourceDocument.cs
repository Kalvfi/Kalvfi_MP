namespace WorksheetGen.Api.Models
{
    internal class SourceDocument
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public string StorageKey { get; set; } = string.Empty;
        public string? ExtractedText { get; set; };
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public Guid OwnerId { get; set; }
        public User Owner { get; set; } = null!;
    }
}
