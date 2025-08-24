using Blog.Configuration;
using Blog.Configuration.Constants;
using Blog.Models.Entities;
using Blog.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Blog.Controllers
{
    public class UsersController : Controller
    {
        private readonly UserManager<UserEntity> _userManager;
        private readonly SignInManager<UserEntity> _signInManager;
        private readonly ApplicationDBContext _dbContext;
        public UsersController(UserManager<UserEntity> userManager,
            SignInManager<UserEntity> signInManager, ApplicationDBContext dbContext)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _dbContext = dbContext;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel viewModel)
        {
            if(!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var user = new UserEntity()
            {
                UserName = viewModel.Email,
                Name = viewModel.Name,
                Email = viewModel.Email
            };

            var result = await _userManager.CreateAsync(user, password: viewModel.Password);

            if(result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: true);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(viewModel);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult LogIn(string? message = null, string? returnUrl = null)
        {
            if(message is not null)
            {
                ViewData["message"] = message;
            }

            if (returnUrl is not null)
            {
                ViewData["returnUrl"] = returnUrl;
            }
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> LogIn(LoginViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var result = await _signInManager.PasswordSignInAsync(viewModel.Email,
                viewModel.Password, viewModel.Rememberme, lockoutOnFailure: false);

            if(result.Succeeded)
            {
                if (!string.IsNullOrWhiteSpace(viewModel.ReturnUrl))
                {
                    return LocalRedirect(viewModel.ReturnUrl);
                }
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Nombre de usuario o contraseña incorrectos.");
                return View(viewModel);
            }
        }

        [HttpPost]
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return RedirectToAction("LogIn");
        }

        [HttpGet]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> List(string? message = null)
        {
            var users = await _dbContext.Users
                .Select(user => new UserViewModel
                {
                    Id = user.Id,
                    Email = user.Email!
                }).ToListAsync();

            var userListViewModel = new UserListViewModel()
            {
                Users = users,
                Message = message
            };

            return View(userListViewModel);
        }

        [HttpGet]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> UserRoles(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if(user is null)
            {
                return RedirectToAction("NotFound", "Home");
            }

            var rolesBelongToUser = await _userManager.GetRolesAsync(user);
            var roles = await _dbContext.Roles.ToListAsync();

            var userRoles = roles.Select(role => new UserRoleViewModel()
            {
                Name = role.Name!,
                HasIt = rolesBelongToUser.Contains(role.Name!)
            });

            var model = new UsersRolesUserViewModel()
            {
                UserId = userId,
                Email = user.Email!,
                Roles = userRoles.OrderBy(role => role.Name)
            };

            return View(model);

        }

        [HttpPost]
        [Authorize(Roles = RoleConstants.Admin)]
        public async Task<IActionResult> EditRoles(EditRoleViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if(user is null)
            {
                return RedirectToAction("NotFound", "Home");
            }

            await _dbContext.UserRoles
                .Where(roles => roles.UserId.Equals(model.UserId))
                .ExecuteDeleteAsync();

            await _userManager.AddToRolesAsync(user, model.SelectedRoles);

            var message = $"Los roles de {user.Email} han sido actualizados";
            return RedirectToAction("List", new { message });
        }

    }
}
