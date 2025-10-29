using SocialLink.Core.Application.Dto.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.Friendship
{
    public class FriendshipDto : BaseDto
    {
        public required string UserAId { get; set; }
        public UserDto? UserA { get; set; }
        public required string UserBId { get; set; }
        public UserDto? UserB { get; set; }
    }
}
