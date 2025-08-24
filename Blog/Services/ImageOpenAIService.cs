using Blog.Configuration;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Images;

namespace Blog.Services
{
    public class ImageOpenAIService: IImageService
    {

        private readonly IOptions<IAConfigurations> _options;
        private readonly OpenAIClient _openAIClient;

        private string GenerateMainPrompt(string title)
        {
             string prompt = $"""
             Una imagen foto-realista inspirada en el tema '{title}'.

             La escena debe reflejar el concepto central del artículo con una composición atractiva.

             La iluminación debe ser natural y realista, con una profundidad de campo bien definida.

             La imagen debe ser moderna, evitando clichés exagerados.
             """;

            return prompt;
        }
        

        public ImageOpenAIService(IOptions<IAConfigurations> options, OpenAIClient openAIClient)
        {
            _options = options;
            _openAIClient = openAIClient;
        }

        public async Task<byte[]> GenerateFrontImage(string title)
        {
            var imageGenerationOptions = new ImageGenerationOptions()
            {
                Quality = GeneratedImageQuality.Standard,
                Size = GeneratedImageSize.W1792xH1024,
                Style = GeneratedImageStyle.Natural,
                ResponseFormat = GeneratedImageFormat.Bytes
            };

            var imageModel = _options.Value.ImageModel;
            var imageClient = _openAIClient.GetImageClient(imageModel);

            var generatedImage = await imageClient.GenerateImageAsync(GenerateMainPrompt(title), imageGenerationOptions);
            var bytes = generatedImage.Value.ImageBytes.ToArray();
            return bytes;
        }
    }
}
