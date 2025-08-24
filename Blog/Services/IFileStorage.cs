namespace Blog.Services
{
    public interface IFileStorage
    {
        Task<string> Storage(string container, IFormFile file);
        Task Remove(string? path, string container);

        async Task<string> Edit(string? path, string container, IFormFile file)
        {
            await Remove(path, container);
            return await Storage(container, file);
        }
    }
}
