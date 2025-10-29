using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.Account
{
    public class ResetPasswordDto
    {
        public required string UserId { get; set; }

        public required string Token { get; set; }

        public required string Password { get; set; }
    }
}
