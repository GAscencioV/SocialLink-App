using SocialLink.Core.Application.ViewModels.User;

namespace SocialLink.Core.Application.ViewModels.Friendship
{
    public class FriendshipViewModel
    {
        public required string UserAId { get; set; }
        public UserViewModel? UserA { get; set; }
        public required string UserBId { get; set; }
        public UserViewModel? UserB { get; set; }
    }
}
