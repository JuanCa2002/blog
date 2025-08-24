using Blog.Configuration;
using Blog.Models.Entities;
using Blog.Models.ViewModels;
using Blog.Services;
using Blog.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Blog.Controllers
{
    public class CommentsController: Controller
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly IUserService _userService;
        public CommentsController(ApplicationDBContext dbContext,
            IUserService userService)
        {
            _dbContext = dbContext;
            _userService = userService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Comment(EntryCommentViewModel model)
        {
            if(!ModelState.IsValid)
            {
                return RedirectToAction("Detail", "Entries", new {id = model.Id});
            }

            var entryExists = await _dbContext.Entries
                .AnyAsync(entry => entry.Id == model.Id);

            if (!entryExists)
            {
                return RedirectToAction("NotFound", "Home");
            }

            var userId = _userService.GetUserId();

            var comment = new CommentEntity()
            {
                EntryId = model.Id,
                UserId = userId,
                Body = model.Body,
                PublishDate = DateTime.UtcNow,
                Exists = true
            };

            _dbContext.Comments.Add(comment);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction("Detail", "Entries", new { id = model.Id});
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _dbContext.Comments
                .FirstOrDefaultAsync(comment => comment.Id == id);

            if (comment is null)
            {
                return RedirectToAction("NotFound", "Home");
            }

            var userId = _userService.GetUserId();
            var allowToEraseComments = await _userService.UserAllowToEraseComments();

            if (userId != comment.UserId && !allowToEraseComments)
            {
                var returnUrl = HttpContext.GetReturnUrl();
                return RedirectToAction("LogIn", "Users", new { returnUrl });
            }

            return View(comment);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _dbContext.Comments
                .FirstOrDefaultAsync(comment => comment.Id == id);

            if(comment is null)
            {
                return RedirectToAction("NotFound", "Home");
            }

            var userId = _userService.GetUserId();
            var allowToEraseComments = await _userService.UserAllowToEraseComments();

            if (userId != comment.UserId && !allowToEraseComments)
            {
                var returnUrl = HttpContext.GetReturnUrl();
                return RedirectToAction("LogIn", "Users", new { returnUrl });
            }

            comment.Exists = false;
            await _dbContext.SaveChangesAsync();
            return RedirectToAction("Detail", "Entries", new { id = comment.EntryId });
        }
    }
}
