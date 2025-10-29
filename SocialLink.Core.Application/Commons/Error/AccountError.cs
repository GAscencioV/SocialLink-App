using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Commons.Error
{
    public class AccountError
    {
        public static BaseError InvalidCredentials => new BaseError("InvalidCredential", "The credentials you entered are incorrect. Please verify and try again.");
        public static BaseError NoUserWithUsername => new BaseError("NoUserWithUsername", "The Username you entered is not associated with any account. Please verify and try again.");
        public static BaseError InactiveUser => new BaseError("InactiveUser", "Your account is currently inactive. To proceed, please confirm your email address by clicking the activation link sent to your inbox.");
        public static BaseError LockedAccount => new BaseError("LockedAccount", "Your account has been locked due to multiple failed attempts. Please try again in 10 minutes. If you don’t remember your password, you can go through the password reset process.");
        public static BaseError UsernameAlreadyTaken(string username) => new BaseError("UsernameAlreadyTaken", $"The username \"{username}\" is already associated with another account. Please choose a different username.");
        public static BaseError EmailAlreadyTaken(string email) => new BaseError("UsernameAlreadyTaken", $"The email \"{email}\" is already associated with another account. Please enter a different email.");
        public static BaseError IdentityError(string error) => new BaseError("IdentityError", error);

    }
}
