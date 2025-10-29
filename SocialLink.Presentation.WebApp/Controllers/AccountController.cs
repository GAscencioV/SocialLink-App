using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.Account;
using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Application.ViewModels.Account;
using SocialLink.Core.Application.ViewModels.User;
using SocialLink.Core.Domain.Entities;
using SocialLink.Infrastructure.Identity.Entity;
using SocialLink.Presentation.WebApp.Helpers;
using System;
using System.Threading.Tasks;

namespace SocialLink.Presentation.WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(IAccountService accountService, IUserService userService, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _accountService = accountService;
            _userService = userService;
            _mapper = mapper;
            _userManager = userManager;
        }
        // GET: AccountController
        public async Task<IActionResult> Index()
        {
            var userSession = await _userManager.GetUserAsync(User);
            if (userSession != null) return RedirectToRoute(new { controller = "Home", action = "Index" });


            return View();
        }

        // POST: AccountController/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel viewModel)
        {
            var userSession = await _userManager.GetUserAsync(User);
            if (userSession != null) return RedirectToRoute(new { controller = "Home", action = "Index" });

            try
            {

                if (!ModelState.IsValid)
                {
                    return View("Index", viewModel);
                }

                var loginDto = _mapper.Map<LoginDto>(viewModel);
                    
                var result = await _accountService.AuthenticateAsync(loginDto);

                if (result.IsFailure) 
                {
                    ViewBag.Message = result.Error.Description;
                    return View("Index", viewModel);
                }

                return RedirectToRoute(new { controller = "Home", action = "Index" });
            }
            catch(Exception e)
            {

                ViewBag.Message = e.Message;
                return View("Index", viewModel);
            }
        }

        // GET: AccountController/Create
        public async Task<IActionResult> Register()
        {
            var userSession = await _userManager.GetUserAsync(User);
            if (userSession != null) return RedirectToRoute(new { controller = "Home", action = "Index" });

            return View();
        }

        // POST: AccountController/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(CreateUserViewModel viewModel)
        {
            try
            {
                var userSession = await _userManager.GetUserAsync(User);
                if (userSession != null) return RedirectToRoute(new { controller = "Home", action = "Index" });

                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }

                var applicationUser = _mapper.Map<ApplicationUserDto>(viewModel);
                string origin = Request?.Headers?.Origin.ToString() ?? string.Empty;

                var identiytResult = await _accountService.RegisterUser(applicationUser, origin);

                if (identiytResult.IsFailure)
                {
                    ViewBag.Message = identiytResult.Error.Description;
                    return View(viewModel);
                }

                var user = _mapper.Map<UserDto>(viewModel);
                user.Id = identiytResult.Value.Id;
                user.ProfileImage = FileManager.Upload(viewModel.ProfileImage, user.Id, "User");

                var userResult = await _userService.CreateAsync(user);

                if (identiytResult.IsFailure)
                {
                    ViewBag.Message = userResult.Error.Description;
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

        // GET: AccountController/ForgotPassword
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // POST: AccountController/ForgotPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(viewModel);
                }
                viewModel.Origin = Request?.Headers?.Origin.ToString() ?? string.Empty;

                var forgotPasswordDto = _mapper.Map<ForgotPasswordDto>(viewModel);

                var result = await _accountService.ForgotPasswordAsync(forgotPasswordDto);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    return View(viewModel);
                }

                return RedirectToRoute(new { controller = "Account", action = "Index" });
            }
            catch(Exception e)
            {
                ViewBag.Message = e.Message;
                return View(viewModel);
            }
        }

        // GET: AccountController/Edit/5
        public IActionResult ResetPassword(string userId, string token)
        {
            ResetPasswordViewModel viewModel = new()
            {
                UserId = userId,
                Token = token,
                ConfirmPassword = "",
                Password = ""
            };
            return View(viewModel);
        }

        // POST: AccountController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid) 
                {
                    return View(viewModel);
                }

                var resetPasswordDto = _mapper.Map<ResetPasswordDto>(viewModel);

                var result = await _accountService.ResetPasswordAsync(resetPasswordDto);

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


        // GET: AccountController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AccountController/Edit/5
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

        // GET: AccountController/ConfirmEmail
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            var result = await _accountService.ConfirmAccountAsync(userId, token);
            return View(result);
        }

        // GET: AccountController/LogOut
        public async Task<IActionResult> LogOut()
        {
            await _accountService.SignOutAsync();
            return RedirectToRoute(new { controller = "Account", action = "Index" });
        }

        // POST: AccountController/Delete/5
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
