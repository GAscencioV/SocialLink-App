using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Interfaces
{
    public interface IAccountService
    {
        Task<Result<ApplicationUserDto>> AuthenticateAsync(LoginDto loginDto);
        Task<Result> ConfirmAccountAsync(string userId, string token);
        Task<Result<ApplicationUserDto>> DeleteAsync(string id);
        Task<Result<ApplicationUserDto>> EditUser(ApplicationUserDto userDto, string origin, bool? isCreated = false);
        Task<Result<ApplicationUserDto>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto);
        Task<Result<ApplicationUserDto>> RegisterUser(ApplicationUserDto userDto, string origin);
        Task<Result<ApplicationUserDto>> ResetPasswordAsync(ResetPasswordDto request);
        Task SignOutAsync();
    }
}
