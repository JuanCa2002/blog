namespace Blog.Services
{
    public interface IUserService
    {
        string? GetUserId();

        Task<bool> UserAllowToDoCRUDEntries();

        Task<bool> UserAllowToEraseComments();
    }
}
