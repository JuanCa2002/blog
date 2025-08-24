namespace Blog.Models.ViewModels
{
    public class EntryDetailViewModel
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Body { get; set; }
        public string? FrontUrl { get; set; }
        public required string MadeBy { get; set; }
        public DateTime PublishDate { get; set; }
        public bool ShowEditionButton { get; set; }
        public bool RemovedEntry { get; set; }

        public IEnumerable<CommentViewModel> Comments { get; set; } = [];
    }
}
