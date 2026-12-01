namespace WorksheetGen.Api.Services
{
    public interface IFileStorageService
    {
        Task<string> StoreAsync(Stream content, string fileName, CancellationToken ct = default);
        Task<byte[]> ReadAsync(string storageKey, CancellationToken ct = default);
        Task DeleteAsync(string storageKey, CancellationToken ct = default);
    }
}
