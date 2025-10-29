using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.FriendshipRequest
{
    public class FriendshipRequestDto : BaseDto
    {
        public DateTime? CreatedAt { get; set; }
        public required string SenderId { get; set; }
        public UserDto? Sender { get; set; }
        public required string ReceiverId { get; set; }
        public UserDto? Receiver { get; set; }
        public FriendRequestStatus Status { get; set; }
    }
}
