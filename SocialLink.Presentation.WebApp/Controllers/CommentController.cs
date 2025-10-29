using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SocialLink.Core.Application.Dto.Comment;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Application.ViewModels.Comment;
using SocialLink.Infrastructure.Identity.Entity;
using System.Threading.Tasks;

namespace SocialLink.Presentation.WebApp.Controllers
{
    [Authorize]
    public class CommentController : Controller
    {
        private readonly ICommentService _commentService;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommentController(ICommentService commentService, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _commentService = commentService;
            _mapper = mapper;
            _userManager = userManager;
        }
        // GET: CommentController
        public ActionResult Index()
        {
            return View();
        }

        // GET: CommentController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CommentController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CommentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(SaveCommentViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("Save", viewModel);
                }

                var commentDto = _mapper.Map<CommentDto>(viewModel);

                var result = await _commentService.CreateAsync(commentDto);

                if (result.IsFailure)
                {
                    return View("Save",viewModel);
                }

                return RedirectToRoute(new  {controller = "Home", action = "Index" });
            }
            catch(Exception e)
            {
                ViewBag.Message = e.Message;
                return View("Save", viewModel);
            }
        }

        // GET: CommentController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CommentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CommentController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CommentController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
