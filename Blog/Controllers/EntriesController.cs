using Blog.Configuration;
using Blog.Configuration.Constants;
using Blog.Models.Entities;
using Blog.Models.ViewModels;
using Blog.Services;
using Blog.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Blog.Controllers
{
    public class EntriesController : Controller
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly IFileStorage _fileStorage;
        private readonly IUserService _userService;
        private readonly IChatService _chatService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IImageService _imageService;
        public EntriesController(ApplicationDBContext dbContext,
            IFileStorage fileStorage, IUserService userService,
            IChatService chatService, IWebHostEnvironment webHostEnvironment,
            IImageService imageService)
        {
            _dbContext = dbContext;
            _fileStorage = fileStorage;
            _userService = userService;
            _chatService = chatService;
            _webHostEnvironment = webHostEnvironment;
            _imageService = imageService;
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var entry = await _dbContext.Entries
                .IgnoreQueryFilters()
                .Include(entry => entry.UserOwner)
                .Include(entry => entry.Comments)
                    .ThenInclude(comment => comment.User)
                .FirstOrDefaultAsync(entry => entry.Id == id);

            if(entry is null)
            {
                return RedirectToAction("NotFound", "Home");
            }

            var allowToEditEntry = await _userService.UserAllowToDoCRUDEntries();

            if(!entry.Exists && !allowToEditEntry)
            {
                var returnUrl = HttpContext.GetReturnUrl();
                return RedirectToAction("LogIn", "Users", new {returnUrl});
            }

            var allowToEraseComments = await _userService.UserAllowToEraseComments();
            var userId = _userService.GetUserId();

            var model = new EntryDetailViewModel()
            {
                Id = entry.Id,
                Title = entry.Title,
                Body = entry.Body,
                FrontUrl = entry.FrontUrl,
                MadeBy = entry.UserOwner!.Name,
                PublishDate = entry.PublishDate,
                ShowEditionButton = allowToEditEntry,
                RemovedEntry = !entry.Exists,
                Comments = entry.Comments
                .Select(comment => new CommentViewModel()
                {
                    Id = comment.Id,
                    Body = comment.Body,
                    MadeBy = comment.User!.Name,
                    PublishedDate = comment.PublishDate,
                    ShowDeleteButton = allowToEraseComments || (userId == comment.UserId)
                }).AsEnumerable()
            };

            return View(model);
        } 

        [HttpGet]
        [Authorize(Roles = $"{RoleConstants.EntryCRUD}, {RoleConstants.Admin}")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = $"{RoleConstants.EntryCRUD}, {RoleConstants.Admin}")]
        public async Task<IActionResult> Create(EntryCreateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            string? frontUrl = null;

            if ( viewModel.FrontImage is not null)
            {
                frontUrl = await _fileStorage.Storage(GeneralConstants.Container, viewModel.FrontImage);
            } 
            else if(viewModel.IAFrontImage is not null)
            {
                var file = Base64ToIFormFIle(viewModel.IAFrontImage);
                frontUrl = await _fileStorage.Storage(GeneralConstants.Container, file);
            }

            var userId = _userService.GetUserId();

            var entry = new EntryEntity()
            {
                Title = viewModel.Title,
                Body = viewModel.Body,
                PublishDate = DateTime.UtcNow,
                FrontUrl = frontUrl,
                UserOwnerId = userId!,
                Exists = true
            };

            _dbContext.Entries.Add(entry);

            await _dbContext.SaveChangesAsync();

            return RedirectToAction("Detail", new { entry.Id });
        }

        [HttpGet]
        [Authorize(Roles = $"{RoleConstants.EntryCRUD}, {RoleConstants.Admin}")]
        public async Task<IActionResult> Edit(int id)
        {
            var entry = await _dbContext.Entries
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(entry => entry.Id == id);

            if(entry is null)
            {
                return RedirectToAction("NotFound", "Home");
            }

            var model = new EntryEditViewModel()
            {
                Id = entry.Id,
                Title = entry.Title,
                Body = entry.Body,
                CurrentFrontImage = entry.FrontUrl
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = $"{RoleConstants.EntryCRUD}, {RoleConstants.Admin}")]
        public async Task<IActionResult> Edit(EntryEditViewModel model)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }

            var foundEntry = await _dbContext.Entries
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(entry => entry.Id == model.Id);

            if(foundEntry is null)
            {
                return RedirectToAction("NotFound", "Home");
            }

            string? frontUrl = null;

            if(model.FrontImage is not null)
            {
                frontUrl = await _fileStorage
                    .Edit(model.CurrentFrontImage, GeneralConstants.Container ,model.FrontImage);
            }
            else if (model.IAFrontImage is not null)
            {
                var file = Base64ToIFormFIle(model.IAFrontImage);
                frontUrl = await _fileStorage
                    .Edit(model.CurrentFrontImage, GeneralConstants.Container, file);
            }
            else if (model.RemoveImage)
            {
                await _fileStorage.Remove(model.CurrentFrontImage, GeneralConstants.Container);
            }
            else
            {
                frontUrl = foundEntry.FrontUrl;
            }

            var userId = _userService.GetUserId();

            foundEntry.Title = model.Title;
            foundEntry.Body = model.Body;
            foundEntry.FrontUrl = frontUrl;
            foundEntry.UserUpdateId = userId;

            await _dbContext.SaveChangesAsync();
            return RedirectToAction("Detail", new { foundEntry.Id });
        }

        [HttpPost]
        [Authorize(Roles = $"{RoleConstants.Admin}, {RoleConstants.EntryCRUD}")]
        public async Task<IActionResult> ChangeState(int id, bool exists)
        {
            var entry = await _dbContext.Entries
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(entry => entry.Id == id);

            if(entry is null)
            {
                return RedirectToAction("NotFound", "Home");
            }

            entry.Exists = exists;
            await _dbContext.SaveChangesAsync();
            return RedirectToAction("Detail", new { entry.Id });
        }

        [HttpGet]
        public async Task GenerateBody([FromQuery] string title )
        {
            if(string.IsNullOrWhiteSpace(title))
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                await Response.WriteAsync("El título no puede estar vacío.");
                return;
            }

            await foreach(var segment in _chatService.GenerateBodyStream(title))
            {
                await Response.WriteAsync(segment);
                await Response.Body.FlushAsync();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GenerateImage([FromQuery] string title)
        {
            if (string.IsNullOrEmpty(title))
            {
                return BadRequest("El título no puede estar vacío.");
            }

            if (_webHostEnvironment.IsDevelopment())
            {
                var pathImage = Path.Combine(_webHostEnvironment.WebRootPath, "img", "ia-test-image.png");
                var imageBytes = await System.IO.File.ReadAllBytesAsync(pathImage);
                await Task.Delay(1000);
                return File(imageBytes, "image/png");
            }

            var bytes = await _imageService.GenerateFrontImage(title);

            return File(bytes, "image/png");
        }

        [HttpGet]
        public async Task<IActionResult> WithNegativeComments()
        {
            var entriesWithNegativeComments = await _dbContext.Entries
                .Where(entry => entry.Comments.Where(comment => comment.Score == 2 || comment.Score == 1).Any())
                .OrderByDescending(entry => entry.Comments.Where(comment => comment.Score == 2 || comment.Score == 1).Count())
                .Select(entry => new EntryWithNegativeCommentsViewModel()
                {
                    Id = entry.Id,
                    Title = entry.Title,
                    NegativeCommentQuantity = entry.Comments.Where(comment => comment.Score == 2 || comment.Score == 1).Count()
                }).ToListAsync();
            var model = new EntriesWithNegativeCommentsViewModel
            {
                Entries = entriesWithNegativeComments
            };
            return View(model);
        }

        private IFormFile Base64ToIFormFIle(string base64)
        {
            byte[] bytes = Convert.FromBase64String(base64);
            var stream = new MemoryStream(bytes);
            var file = new FormFile(stream, 0, bytes.Length, "image", "image.png")
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/png"
            };
            return file;
        }


    }
}
