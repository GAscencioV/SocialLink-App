using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Application.ViewModels.Post;
using SocialLink.Infrastructure.Identity.Entity;
using System.Diagnostics;
using System.Threading.Tasks;

namespace SocialLink.Presentation.WebApp.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IPostService _postService;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ILogger<HomeController> logger, IPostService postService, UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _logger = logger;
            _postService = postService;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _postService.GetAllMyPostAsync(user.Id);
            return View(_mapper.Map<List<PostViewModel>>(result.Value));
        }
    }
}
