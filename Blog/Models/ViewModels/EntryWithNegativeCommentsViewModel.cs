namespace Blog.Models.ViewModels
{
    public class EntryWithNegativeCommentsViewModel
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public int NegativeCommentQuantity { get; set; }
    }
}
