namespace Blog.Models.ViewModels
{
    public class CommentViewModel
    {
        public int Id { get; set; }
        public required string Body { get; set; }
        public required string MadeBy { get; set; }
        public DateTime PublishedDate { get; set; }
        public bool ShowDeleteButton { get; set; }

    }
}
