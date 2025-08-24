namespace Blog.Services
{
    public interface IFeelingsAnalysisService
    {
        Task AnalyzePendingComments();
        Task ProcessPendingBatches();
    }
}
