using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SocialLink.Core.Application.Dto.Friendship;
using SocialLink.Core.Application.Dto.FriendshipRequest;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Application.ViewModels.FriendshipRequest;
using SocialLink.Core.Application.ViewModels.User;
using SocialLink.Core.Domain.Enums;
using SocialLink.Infrastructure.Identity.Entity;
using System.Threading.Tasks;

namespace SocialLink.Presentation.WebApp.Controllers
{
    [Authorize]
    public class FriendshipRequestController : Controller
    {
        private readonly IFriendshipRequestService _friendshipRequestService;
        private readonly IFriendshipService _friendshipService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        public FriendshipRequestController(IMapper mapper, UserManager<ApplicationUser> userManager, IFriendshipRequestService friendshipRequestService, IUserService userService, IFriendshipService friendshipService)
        {
            _mapper = mapper;
            _userManager = userManager;
            _friendshipRequestService = friendshipRequestService;
            _userService = userService;
            _friendshipService = friendshipService;
        }

        // GET: FriendshipRequestController
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _friendshipRequestService.GetAllMyRelated(user.Id);
            var friendshipList = _mapper.Map<List<FriendshipRequestViewModel>>(result.Value);
            HomeFriendshipRequestViewModel viewModel = new()
            {
                Received = friendshipList.Where(fr => fr.ReceiverId.ToUpper() == user.Id.ToUpper() && fr.Status == FriendRequestStatus.PENDING).ToList(),
                Sent = friendshipList.Where(fr => fr.SenderId == user.Id).ToList(),
            };
            return View(viewModel);
        }

        // GET: FriendshipRequestController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: FriendshipRequestController/Create
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _userService.GetAllAsync();
            return View(_mapper.Map<List<UserViewModel>>(result.Value.Where(u => u.Id != user.Id)));
        }

        // POST: FriendshipRequestController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string userId)
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _userService.GetAllAsync();
            var userList = _mapper.Map<List<UserViewModel>>(result.Value.Where(u => u.Id != user.Id));
            try
            {
                if (userId == null)
                {
                    ViewBag.Message = "Must to select an user";
                    return View(userList);
                }

                FriendshipRequestDto friendship = new()
                {
                    ReceiverId = userId,
                    SenderId = user.Id
                };

                var createResult = await _friendshipRequestService.CreateAsync(friendship);

                if (createResult.IsFailure)
                {
                    ViewBag.Message = createResult.Error.Description;
                    return View(userList);
                }

                return RedirectToAction(nameof(Index));
            }
            catch(Exception e)
            {
                ViewBag.Message = e.Message;
                return View(userList);
            }
        }

        // GET: FriendshipRequestController/Edit/5
        public async Task<IActionResult> Edit(string id, bool isAccepting)
        {
            var result = await _friendshipRequestService.GetByIdAsync(id);
            var friendshipRequest = _mapper.Map<ResponseFriendshipRequestViewModel>(result.Value);
            ViewBag.IsAccepting = isAccepting;
            return View("Response", friendshipRequest);
        }

        // POST: FriendshipRequestController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ResponseFriendshipRequestViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                var friendshipDto = _mapper.Map<FriendshipRequestDto>(viewModel);

                var result = await _friendshipRequestService.UpdateAsync(friendshipDto);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }

                if (viewModel.Status == FriendRequestStatus.ACCEPTED)
                {
                    FriendshipDto newFriendship = new()
                    {
                        UserAId = viewModel.SenderId,
                        UserBId = viewModel.ReceiverId,
                    };

                    var friendshipResult = await _friendshipService.CreateAsync(newFriendship);

                    if (friendshipResult.IsFailure)
                    {
                        ViewBag.Message = friendshipResult.Error.Description;
                        return View(viewModel);
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            catch(Exception e)
            {
                ViewBag.Message = e.Message;
                return View();
            }
        }

        // GET: FriendshipRequestController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: FriendshipRequestController/Delete/5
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
