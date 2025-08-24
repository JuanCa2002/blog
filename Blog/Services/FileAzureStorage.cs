
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System.Runtime.InteropServices;

namespace Blog.Services
{
    public class FileAzureStorage : IFileStorage
    {
        private readonly string connectionString;
        public FileAzureStorage(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("AzureStorageConnection")!;
        }
        public async Task Remove(string? path, string container)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }
            var client = new BlobContainerClient(connectionString, container);
            await client.CreateIfNotExistsAsync();
            var fileName = Path.GetFileName(path);
            var blob = client.GetBlobClient(fileName);

            await blob.DeleteIfExistsAsync();

        }

        public async Task<string> Storage(string container, IFormFile file)
        {
            var client = new BlobContainerClient(connectionString, container);
            await client.CreateIfNotExistsAsync();
            client.SetAccessPolicy(PublicAccessType.Blob);

            var extension = Path.GetExtension(file.Name);
            var fileName = $"{Guid.NewGuid()}{extension}";
            var blob = client.GetBlobClient(fileName);

            var blobHttpHeaders = new BlobHttpHeaders();
            blobHttpHeaders.ContentType = file.ContentType;

            await blob.UploadAsync(file.OpenReadStream(), blobHttpHeaders);
            return blob.Uri.ToString();
        }
    }
}
