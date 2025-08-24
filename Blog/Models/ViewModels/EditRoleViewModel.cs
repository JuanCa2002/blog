namespace Blog.Models.ViewModels
{
    public class EditRoleViewModel
    {
        public required string UserId { get; set; }
        public List<string> SelectedRoles { get; set; } = [];
    }
}
