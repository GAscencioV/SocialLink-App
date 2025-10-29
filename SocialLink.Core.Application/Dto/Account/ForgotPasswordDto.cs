using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.Account
{
    public class ForgotPasswordDto
    {
        public required string UserName { get; set; }
        public required string Origin { get; set; }
    }
}
