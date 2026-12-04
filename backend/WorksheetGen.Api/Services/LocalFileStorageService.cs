namespace WorksheetGen.Api.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        public async Task DeleteAsync(string storageKey, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<byte[]> ReadAsync(string storageKey, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<string> StoreAsync(
            Stream content,
            string fileName,
            CancellationToken ct = default
        )
        {
            throw new NotImplementedException();
        }
    }
}
