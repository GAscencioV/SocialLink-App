using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.User
{
    public class CreateUserViewModel
    {
        public string? Id { get; set; }
        [Required(ErrorMessage = "Must to enter a First Name")]
        [DataType(DataType.Text)]
        public required string FirstName { get; set; }
        [Required(ErrorMessage = "Must to enter a Last Name.")]
        [DataType(DataType.Text)]
        public required string LastName { get; set; }
        [Required(ErrorMessage = "Must to enter an Email.")]
        [DataType(DataType.EmailAddress)]
        public required string Email { get; set; }
        [Required(ErrorMessage = "Must to enter an Username.")]
        [DataType(DataType.Text)]
        public required string Username { get; set; }
        [Required(ErrorMessage = "Must to enter a Password.")]
        [DataType(DataType.Password)]
        public required string Password { get; set; }
        [Required(ErrorMessage = "Must to enter a Password.")]
        [Compare(nameof(Password), ErrorMessage = "Password and Confirm Password does not match.")]
        [DataType(DataType.Password)]
        public required string ConfirmPassword { get; set; }
        [Required(ErrorMessage = "Must to enter a Phone Number.")]
        [DataType(DataType.PhoneNumber)]
        public required string Phone { get; set; }
        [Required(ErrorMessage = "Must to upload a Profile Image.")]
        [DataType(DataType.Upload)]
        public required IFormFile ProfileImage { get; set; }
    }
}
