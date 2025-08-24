using Blog.Configuration;
using Blog.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Blog.Services
{
    public class FeelingsAnalysisOpenAIService: IFeelingsAnalysisService
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly IOptions<IAConfigurations> _options;
        private readonly HttpClient _httpClient;
        public FeelingsAnalysisOpenAIService(ApplicationDBContext dbContext,
            IOptions<IAConfigurations> options, HttpClient httpClient)
        {
            _dbContext = dbContext;
            _options = options;
            _httpClient = httpClient;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", options.Value.OpenAIKey);

        }

        public async Task AnalyzePendingComments()
        {
            var pendingCommentAnalysis = await _dbContext.Comments
                .Where(comment => comment.Score == null)
                .Take(1000)
                .Select(comment => new CommentEntity()
                {
                    Id = comment.Id,
                    Body = comment.Body
                })
                .ToListAsync();

            if(!pendingCommentAnalysis.Any())
            {
                return;
            }

            var jsonContent = BuildRequests(pendingCommentAnalysis);

            var inputFileId = await UploadRequestsFile(jsonContent);
            var batchId = await SendBatch(inputFileId);

            await SaveBatchAndUpdateComments(pendingCommentAnalysis, batchId);

        }

        private string BuildRequests(List<CommentEntity> pendingCommentAnalysis)
        {
            var iAConfiguration = _options.Value;

            var requests = new StringBuilder();
            foreach (var pendingComment in pendingCommentAnalysis)
            {
                var request = new
                {
                    custom_id = pendingComment.Id.ToString(),
                    method = "POST",
                    url = "/v1/chat/completions",
                    body = new
                    {
                        model = iAConfiguration.FeelingsModel,
                        messages = new[]
                        {
                            new {role = "system", content = "Eres un analista de sentimientos. Devuelve una puntuación de 1 a 5 según la emoción expresada en el mensaje. Solo debes retornar la puntuación y nada más."},
                            new {role = "user", content = pendingComment.Body}
                        }
                    }
                };

                var jsonRequest = JsonSerializer.Serialize(request);
                requests.AppendLine(jsonRequest);
            }

            var jsonContent = requests.ToString();
            return jsonContent;
        }

        private async Task<string> UploadRequestsFile(string jsonContent)
        {
            var iAConfiguration = _options.Value;

            using var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonContent));
            using var fileContent = new StreamContent(memoryStream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            using var form = new MultipartFormDataContent();
            form.Add(fileContent, "file", "batch_comments.jsonl");
            form.Add(new StringContent("batch"), "purpose");

            HttpResponseMessage responseMessage = await _httpClient
                .PostAsync("https://api.openai.com/v1/files", form);

            string responseContent = await responseMessage.Content.ReadAsStringAsync();

            var inputFielId = JsonDocument.Parse(responseContent)
                .RootElement.GetProperty("id").GetString();

            return inputFielId!;
        }

        private async Task<string> SendBatch(string inputFieldId)
        {
            var iAconfiguration = _options.Value;

            var batchRequest = new
            {
                input_file_id = inputFieldId,
                endpoint = "/v1/chat/completions",
                completion_window = "24h"
            };

            var jsonRequest = JsonSerializer.Serialize(batchRequest);
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/batches", content);
            var jsonResponse = await response.Content.ReadAsStringAsync();

            var batchId = JsonDocument.Parse(jsonResponse)
                .RootElement.GetProperty("id").GetString();
            return batchId!;
        }

        private async Task SaveBatchAndUpdateComments(List<CommentEntity> pendingCommentAnalysis,
            string batchId)
        {
            var batch = new BatchEntity()
            {
                Id = batchId,
                Status = "in_progress",
                CreationDate = DateTime.UtcNow
            };

            _dbContext.Batches.Add(batch);
            await _dbContext.SaveChangesAsync();

            var commentIds = pendingCommentAnalysis
                .Select(comment => comment.Id)
                .ToList();

            await _dbContext.Comments
                .Where(comment => commentIds.Contains(comment.Id))
                .ExecuteUpdateAsync(setters => setters.SetProperty(comment => comment.Score, -1));
        }

        public async Task ProcessPendingBatches()
        {
            var batchesWithoutProcessing = await _dbContext.Batches
                .Where(batch => batch.Status != "failed" &&
                batch.Status != "completed" && batch.Status != "expired")
                .ToListAsync();

            if (!batchesWithoutProcessing.Any())
            {
                return;
            }
            var iAConfiguration = _options.Value;

            foreach( var batch in  batchesWithoutProcessing )
            {
                var response = await _httpClient
                    .GetAsync($"https://api.openai.com/v1/batches/{batch.Id}");
                var stringResponse = await response.Content.ReadAsStringAsync();    
                var jsonResponse = JsonDocument.Parse(stringResponse).RootElement;

                var status = jsonResponse.GetProperty("status").GetString();
                batch.Status = status!;

                if (status!.Equals("completed"))
                {
                    var outputFielId = jsonResponse.GetProperty("output_file_id").GetString();

                    var contentFileResponse = await _httpClient
                        .GetAsync($"https://api.openai.com/v1/files/{outputFielId}/content");

                    var contentAsString = await contentFileResponse.Content.ReadAsStringAsync();

                    var lines = contentAsString
                        .Split("\n", StringSplitOptions.RemoveEmptyEntries);

                    foreach(var line in lines)
                    {
                        var json = JsonDocument.Parse(line).RootElement;
                        var commentId = int.Parse(json.GetProperty("custom_id").GetString()!);
                        var score = int
                            .Parse(json
                            .GetProperty("response")
                            .GetProperty("body")
                            .GetProperty("choices")
                            .EnumerateArray()
                            .First()
                            .GetProperty("message")
                            .GetProperty("content")
                            .GetString()!);

                        var comment = new CommentEntity
                        {
                            Id = commentId
                        };
                        _dbContext.Attach(comment);
                        comment.Score = score;
                    }
                }
            }
            await _dbContext.SaveChangesAsync();
        }
    }
}
