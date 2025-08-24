namespace Blog.Models.ViewModels
{
    public class HomeIndexEntryViewModel
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? FrontUrl { get; set; }
        public DateTime PublishDate { get; set; }
    }
}
