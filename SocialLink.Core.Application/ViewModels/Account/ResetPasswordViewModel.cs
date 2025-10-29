using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.Account
{
    public class ResetPasswordViewModel
    {
        public required string UserId { get; set; }
        public required string Token { get; set; }
        [Required(ErrorMessage = "Must to enter a Password.")]
        [DataType(DataType.Password)]
        public required string Password { get; set; }
        [Required(ErrorMessage = "Must to enter a Password.")]
        [Compare(nameof(Password), ErrorMessage = "Password and Confirm Password does not match.")]
        [DataType(DataType.Password)]
        public required string ConfirmPassword { get; set; }
    }
}
