namespace Blog.Services
{
    public interface IChatService
    {
        Task<string> GenerateBody(string title);
        IAsyncEnumerable<string> GenerateBodyStream(string title);
    }
}
