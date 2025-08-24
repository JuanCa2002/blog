
using Blog.Services;

namespace Blog.Jobs
{
    public class RecurrentFeelingsAnalysis : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        public RecurrentFeelingsAnalysis(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (true)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    Console.WriteLine("Analizando pues...");
                    var feelingsAnalysis = scope.ServiceProvider
                        .GetRequiredService<IFeelingsAnalysisService>();

                    await feelingsAnalysis.AnalyzePendingComments();
                    await feelingsAnalysis.ProcessPendingBatches();
                }
                await Task.Delay(TimeSpan.FromSeconds(7), stoppingToken);
            }
        }
    }
}
