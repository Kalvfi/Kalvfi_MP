namespace WorksheetGen.Api.Dtos.Worksheets
{
    public record SourceAttachment(string FileName, string ContentType, byte[] Data);
}
