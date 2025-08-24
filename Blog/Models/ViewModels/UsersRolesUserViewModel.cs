namespace Blog.Models.ViewModels
{
    public class UsersRolesUserViewModel
    {
        public required string UserId { get; set; }
        public required string Email { get; set; }
        public IEnumerable<UserRoleViewModel> Roles { get; set; } = [];
    }
}
