using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SocialLink.Core.Application.Dto.Post;
using SocialLink.Core.Application.Helpers;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Application.ViewModels.Post;
using SocialLink.Core.Domain.Enums;
using SocialLink.Infrastructure.Identity.Entity;
using SocialLink.Presentation.WebApp.Helpers;

namespace SocialLink.Presentation.WebApp.Controllers
{
    [Authorize]
    public class PostController : Controller
    {
        private readonly IPostService _postService;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;


        public PostController(IPostService postService, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _postService = postService;
            _mapper = mapper;
            _userManager = userManager;
        }
        // GET: PostController
        public IActionResult Index()
        {
            return RedirectToRoute(new { controller = "Home", action = "Index" });
        }

        // GET: PostController/Details/a$1_
        public IActionResult Details(string id)
        {
            return View();
        }

        // GET: PostController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PostController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePostViewModel viewModel)
        {
            try
            {
                if (viewModel.PostType == PostType.IMAGE) ModelState.Remove(nameof(viewModel.YoutubeUrl));
                if (viewModel.PostType == PostType.VIDEO) 
                {
                    ModelState.Remove(nameof(viewModel.PostImage));
                    if (!FormatValidation.IsValidYoutubeUrl(viewModel.YoutubeUrl ?? ""))
                    {
                        ModelState.AddModelError(nameof(viewModel.YoutubeUrl), "The Url must to be a youtube link with valid format.");
                    }
                } 

                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                var userSession = await _userManager.GetUserAsync(User);
                viewModel.UserId = userSession.Id;

                if (viewModel.PostType == PostType.IMAGE) viewModel.MediaContentUrl = FileManager.Upload(viewModel.PostImage, viewModel.UserId, "Post");
                if (viewModel.PostType == PostType.VIDEO) viewModel.MediaContentUrl = viewModel.YoutubeUrl;

                var postDto = _mapper.Map<PostDto>(viewModel);

                var result = await _postService.CreateAsync(postDto);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }

                return RedirectToAction(nameof(Index));
            }
            catch(Exception e)
            {
                ViewBag.Message = e.Message;
                return View(viewModel);
            }
        }

        // GET: PostController/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            var result = await _postService.GetByIdAsync(id);
            var post = _mapper.Map<EditPostViewModel>(result.Value);
            post.YoutubeUrl = post.MediaContentUrl;
            return View(post);
        }

        // POST: PostController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditPostViewModel viewModel)
        {
            try
            {
                if (viewModel.PostType == PostType.IMAGE) ModelState.Remove(nameof(viewModel.YoutubeUrl));
                if (viewModel.PostType == PostType.VIDEO)
                {
                    ModelState.Remove(nameof(viewModel.PostImage));
                    if (!FormatValidation.IsValidYoutubeUrl(viewModel.YoutubeUrl ?? ""))
                    {
                        ModelState.AddModelError(nameof(viewModel.YoutubeUrl), "The Url must to be a youtube link with valid format.");
                    }
                }

                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                if (viewModel.PostType == PostType.IMAGE && viewModel.PostImage !=null) viewModel.MediaContentUrl = FileManager.Upload(viewModel.PostImage, viewModel.UserId, "Post", true, viewModel.MediaContentUrl);
                if (viewModel.PostType == PostType.VIDEO) viewModel.MediaContentUrl = viewModel.YoutubeUrl;

                var postDto = _mapper.Map<PostDto>(viewModel);

                var result = await _postService.UpdateAsync(postDto);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                ViewBag.Message = e.Message;
                return View(viewModel);
            }
        }

        // GET: PostController/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            var result = await _postService.GetByIdAsync(id);
            var post = _mapper.Map<EditPostViewModel>(result.Value);
            return View(post);
        }

        // POST: PostController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(EditPostViewModel viewModel)
        {
            try
            {
                ModelState.Remove(nameof(viewModel.YoutubeUrl));
                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                var post = _mapper.Map<PostDto>(viewModel);


                var result = await _postService.DeleteAsync(post);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception e)
            {
                ViewBag.Message = e.Message;
                return View();
            }
        }
    }
}
