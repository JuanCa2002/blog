namespace Blog.Models.ViewModels
{
    public class EntriesWithNegativeCommentsViewModel
    {
        public IEnumerable<EntryWithNegativeCommentsViewModel> Entries { get; set; } = [];
    }
}
