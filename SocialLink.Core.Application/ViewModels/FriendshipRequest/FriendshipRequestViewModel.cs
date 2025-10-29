using SocialLink.Core.Application.ViewModels.User;
using SocialLink.Core.Domain.Enums;

namespace SocialLink.Core.Application.ViewModels.FriendshipRequest
{
    public class FriendshipRequestViewModel
    {
        public DateTime? CreatedAt { get; set; }
        public string? Id { get; set; }
        public required string SenderId { get; set; }
        public UserViewModel? Sender { get; set; }
        public required string ReceiverId { get; set; }
        public UserViewModel? Receiver { get; set; }
        public FriendRequestStatus Status { get; set; }
    }
}
