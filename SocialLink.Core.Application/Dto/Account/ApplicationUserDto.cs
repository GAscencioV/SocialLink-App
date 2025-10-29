using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.Account
{
    public class ApplicationUserDto
    {
        public string? Id { get; set; }
        public bool EmailConfirmed { get; set; }
        public required string Email { get; set; }
        public required string Username { get; set; }
        public required string Phone { get; set; }
        public required string Password { get; set; }
    }
}
