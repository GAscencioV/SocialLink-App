using SocialLink.Core.Application.ViewModels.User;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.FriendshipRequest
{
    public class ResponseFriendshipRequestViewModel
    {
        public string? Id { get; set; }
        public required string SenderId { get; set; }
        public required string ReceiverId { get; set; }
        public FriendRequestStatus Status { get; set; } = FriendRequestStatus.PENDING;
    }
}
