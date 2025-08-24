namespace Blog.Models.ViewModels
{
    public class UserListViewModel
    {
        public IEnumerable<UserViewModel> Users { get; set; } = [];
        public string? Message { get; set; }
    }
}
