using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.Account
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Must to enter an Username.")]
        [DataType(DataType.Text)]
        public required string UserName { get; set; }
        public string? Origin { get; set; }

    }
}
