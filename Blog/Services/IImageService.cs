namespace Blog.Services
{
    public interface IImageService
    {
        Task<byte[]> GenerateFrontImage(string title);
    }
}
