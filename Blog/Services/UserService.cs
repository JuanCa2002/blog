using Blog.Configuration.Constants;
using Blog.Models.Entities;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Blog.Services
{
    public class UserService: IUserService
    {
        private readonly UserManager<UserEntity> _userManager;
        private readonly HttpContext httpContext;
        private readonly UserEntity currentUser;
        private static readonly string[] CRUDEntriesRoles = 
            { RoleConstants.Admin, RoleConstants.EntryCRUD };
        private static readonly string[] EraserCommentsRoles =
            { RoleConstants.Admin, RoleConstants.CommentEraser };
        public UserService(IHttpContextAccessor httpContextAccessor, 
            UserManager<UserEntity> userManager)
        {
            _userManager = userManager;
            httpContext = httpContextAccessor.HttpContext!;
            currentUser = new UserEntity { Id = GetUserId()! };
        }

        public async Task<bool> UserAllowToDoCRUDEntries()
        {
            return await UserIsInRole(CRUDEntriesRoles);
        }

        public async Task<bool> UserAllowToEraseComments()
        {
            return await UserIsInRole(EraserCommentsRoles);
        }

        private async Task<bool> UserIsInRole(IEnumerable<string> roles)
        {
            var userRoles = await _userManager.GetRolesAsync(currentUser);
            return roles.Any(userRoles.Contains);
        }

        public string? GetUserId()
        {
            var idClaim = httpContext.User.Claims
                .Where(claim => claim.Type.Equals(ClaimTypes.NameIdentifier))
                .FirstOrDefault();

            if(idClaim is null)
            {
                return null;
            }

            return idClaim.Value;
        }
    }
}
