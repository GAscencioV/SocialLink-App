using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using SocialLink.Core.Application.Commons.Error;
using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto;
using SocialLink.Core.Application.Dto.Account;
using SocialLink.Core.Application.Dto.Email;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Infrastructure.Identity.Entity;
using System.Text;

namespace SocialLink.Infrastructure.Identity.Service
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;

        public AccountService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailService emailService, IMapper mapper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _mapper = mapper;
        }
        public async Task<Result<ApplicationUserDto>> AuthenticateAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByNameAsync(loginDto.UserName);
            if (user == null) return Result<ApplicationUserDto>.Failure(AccountError.InvalidCredentials);

            var passwordVerify = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!passwordVerify) return Result<ApplicationUserDto>.Failure(AccountError.InvalidCredentials);

            if (!user.EmailConfirmed) return Result<ApplicationUserDto>.Failure(AccountError.InactiveUser);

            var result = await _signInManager.PasswordSignInAsync(user.UserName, loginDto.Password, false, true);

            if (!result.Succeeded) 
            {
                if (result.IsLockedOut) return Result<ApplicationUserDto>.Failure(AccountError.LockedAccount);
                return Result<ApplicationUserDto>.Failure(AccountError.InvalidCredentials);
            }

            return Result<ApplicationUserDto>.Success(_mapper.Map<ApplicationUserDto>(user));
        }

        public async Task<Result> ConfirmAccountAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Result.Failure(GenericError.NotFound("User"));
            }

            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
            {
                return Result.Failure(new BaseError("UnknwnError", $"An error occurred while confirming this email {user.Email}"));

            }

            return Result.Success();
        }

        public Task<Result<ApplicationUserDto>> DeleteAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<Result<ApplicationUserDto>> EditUser(ApplicationUserDto userDto, string origin, bool? isCreated = false)
        {
            throw new NotImplementedException();
        }

        public async Task<Result<ApplicationUserDto>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
        {

            var user = await _userManager.FindByNameAsync(forgotPasswordDto.UserName);

            if (user == null) return Result<ApplicationUserDto>.Failure(AccountError.NoUserWithUsername);

            var resetUri = await GetResetPasswordUri(user, forgotPasswordDto.Origin);
            user.EmailConfirmed = false;

            await _userManager.UpdateAsync(user);

            await _emailService.SendAsync(new EmailDto()
            {
                To = user.Email,
                HtmlBody = $"Please reset your password account visiting this URL {resetUri}",
                Subject = "Reset password"
            });

            return Result<ApplicationUserDto>.Success(_mapper.Map<ApplicationUserDto>(user)); 
        }

        public async Task<Result<ApplicationUserDto>> RegisterUser(ApplicationUserDto userDto, string origin)
        {
            var userWithSameUserName = await _userManager.FindByNameAsync(userDto.Username);
            if (userWithSameUserName != null) return Result<ApplicationUserDto>.Failure(AccountError.UsernameAlreadyTaken(userWithSameUserName.UserName));

            var userWithSameEmail = await _userManager.FindByEmailAsync(userDto.Email);
            if (userWithSameEmail != null) return Result<ApplicationUserDto>.Failure(AccountError.EmailAlreadyTaken(userWithSameEmail.Email));

            var user = _mapper.Map<ApplicationUser>(userDto);

            var result = await _userManager.CreateAsync(user, userDto.Password);
            if (!result.Succeeded) 
                return Result<ApplicationUserDto>.Failure(AccountError.IdentityError(string.Join(" - ", result.Errors.Select(e => e.Description))));

            string verificationUri = await GetVerificationEmailUri(user, origin);
            await _emailService.SendAsync(new EmailDto()
            {
                To = userDto.Email,
                HtmlBody = $"Please confirm yout account visiting this URL {verificationUri}",
                Subject = "Confirm registration"
            });

            return Result<ApplicationUserDto>.Success(_mapper.Map<ApplicationUserDto>(user));

        }

        public async Task<Result<ApplicationUserDto>> ResetPasswordAsync(ResetPasswordDto request)
        {

            var user = await _userManager.FindByIdAsync(request.UserId);

            if (user == null) return Result<ApplicationUserDto>.Failure(AccountError.InvalidCredentials);

            var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token));
            var result = await _userManager.ResetPasswordAsync(user, token, request.Password);
            
            if (!result.Succeeded) Result<ApplicationUserDto>.Failure(AccountError.InvalidCredentials);

            user.EmailConfirmed = true;
            await _userManager.UpdateAsync(user);

            return Result<ApplicationUserDto>.Success(_mapper.Map<ApplicationUserDto>(user));
        }

        public async Task SignOutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        private async Task<string> GetVerificationEmailUri(ApplicationUser user, string origin)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var route = "Account/ConfirmEmail";
            var completeUrl = new Uri(string.Concat(origin, "/", route));// origin = https://localhost:58296 route=Login/ConfirmEmail
            var verificationUri = QueryHelpers.AddQueryString(completeUrl.ToString(), "userId", user.Id);
            verificationUri = QueryHelpers.AddQueryString(verificationUri.ToString(), "token", token);

            return verificationUri;
        }

        private async Task<string> GetResetPasswordUri(ApplicationUser user, string origin)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var route = "Account/ResetPassword";
            var completeUrl = new Uri(string.Concat(origin, "/", route));// origin = https://localhost:58296 route=Login/ConfirmEmail
            var resetUri = QueryHelpers.AddQueryString(completeUrl.ToString(), "userId", user.Id);
            resetUri = QueryHelpers.AddQueryString(resetUri.ToString(), "token", token);

            return resetUri;
        }

    }
}
