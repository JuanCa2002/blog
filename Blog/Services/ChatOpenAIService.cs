using Blog.Configuration;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;

namespace Blog.Services
{
    public class ChatOpenAIService: IChatService
    {
        private readonly IOptions<IAConfigurations> _options;
        private readonly OpenAIClient _openAIClient;

        private readonly string systemPromptGenerateBody = """
            Eres un escritor famoso, experto en temas variados.
            Escribes articulos en tono jovial y amigable.
            Te esfuerzas para que los principiantes entiendan las cosas dando ejemplos practicos.
            """;

        private static string GetPromptGenerateBody(string title) => $"""
            Crear un artículo para un blog. El título del articulo será {title}.

            Si lo entiendes conveniente, debes insertar tips.

            El formato de la respuesta es HTML. Por tanto, debes colocar negritas donde consideres,
            títulos, subtítulos, entre otras cosas que ayuden a resaltar el formato.

            La respuesta no debe ser un documento HTML, sino solamente el artículo en formato HTML,
            con sus párrafos bien separados. Por tanto, nada de DOCTYPE, ni head, ni body. Solo el artículo.

            No incluyas el título del artículo en el artículo.

            """;
        public ChatOpenAIService(IOptions<IAConfigurations> options, OpenAIClient openAIClient)
        {
            _options = options;
            _openAIClient = openAIClient;
        }

        public async Task<string> GenerateBody(string title)
        {
            var textModel = _options.Value.TextModel;
            var chatClient = _openAIClient.GetChatClient(textModel);

            var systemMessage = new SystemChatMessage(systemPromptGenerateBody);
            var promptUser = GetPromptGenerateBody(title);

            var userMessage = new UserChatMessage(promptUser);

            ChatMessage[] messages = { systemMessage, userMessage };
            var response = await chatClient.CompleteChatAsync(messages);
            var body = response.Value.Content[0].Text;
            return body;
        }

        public async IAsyncEnumerable<string> GenerateBodyStream(string title)
        {
            var textModel = _options.Value.TextModel;
            var chatClient = _openAIClient.GetChatClient(textModel);

            var systemMessage = new SystemChatMessage(systemPromptGenerateBody);
            var promptUser = GetPromptGenerateBody(title);

            var userMessage = new UserChatMessage(promptUser);
            ChatMessage[] messages = { systemMessage, userMessage };

            await foreach(var completionUpdate in chatClient.CompleteChatStreamingAsync(messages))
            {
                foreach(var content in completionUpdate.ContentUpdate)
                {
                    yield return content.Text;
                }
            }
        }
    }
}
