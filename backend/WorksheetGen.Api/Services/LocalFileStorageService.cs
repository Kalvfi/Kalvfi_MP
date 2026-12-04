namespace WorksheetGen.Api.Services
{
    public class LocalFileStorageService(
        IWebHostEnvironment environment,
        IConfiguration configuration,
        ILogger<LocalFileStorageService> logger
    ) : IFileStorageService
    {
        private readonly string storageRoot = Path.GetFullPath(
            configuration["FileStorage:RootPath"] ?? "App_Data/sources",
            environment.ContentRootPath
        );

        public async Task<string> StoreAsync(
            Stream content,
            string fileName,
            CancellationToken ct = default
        )
        {
            ct.ThrowIfCancellationRequested();
            Directory.CreateDirectory(storageRoot);

            string storageKey = Guid.NewGuid().ToString("N");
            string destinationPath = GetPath(storageKey);
            string temporaryPath = destinationPath + ".tmp";
            FileStream temporaryFile = new(
                temporaryPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 64 * 1024,
                useAsync: true
            );

            try
            {
                await using (temporaryFile)
                {
                    await content.CopyToAsync(temporaryFile, ct);
                }

                ct.ThrowIfCancellationRequested();
                File.Move(temporaryPath, destinationPath);
                return storageKey;
            }
            catch
            {
                try
                {
                    File.Delete(temporaryPath);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    logger.LogWarning(ex, "Could not remove temporary source file {StorageKey}.", storageKey);
                }

                throw;
            }
        }

        public Task<byte[]> ReadAsync(string storageKey, CancellationToken ct = default) =>
            File.ReadAllBytesAsync(GetPath(storageKey), ct);

        public Task DeleteAsync(string storageKey, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            File.Delete(GetPath(storageKey));
            return Task.CompletedTask;
        }

        private string GetPath(string storageKey)
        {
            if (!Guid.TryParseExact(storageKey, "N", out Guid id))
                throw new ArgumentException("Invalid storage key.", nameof(storageKey));

            return Path.Combine(storageRoot, id.ToString("N"));
        }
    }
}
