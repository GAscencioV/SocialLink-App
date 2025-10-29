using SocialLink.Core.Application.ViewModels.Attack;
using SocialLink.Core.Application.ViewModels.BattleshipGame;
using SocialLink.Core.Application.ViewModels.Comment;
using SocialLink.Core.Application.ViewModels.Friendship;
using SocialLink.Core.Application.ViewModels.FriendshipRequest;
using SocialLink.Core.Application.ViewModels.Post;
using SocialLink.Core.Application.ViewModels.Reaction;

namespace SocialLink.Core.Application.ViewModels.User
{
    public class UserViewModel
    {
        public required string Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Username { get; set; }
        public required string Phone { get; set; }
        public required string ProfileImage { get; set; }
        public ICollection<PostViewModel>? Posts { get; set; }
        public ICollection<CommentViewModel>? Comments { get; set; }
        public ICollection<ReactionViewModel>? Reactions { get; set; }
        public ICollection<FriendshipRequestViewModel>? FriendshipsSent { get; set; }
        public ICollection<FriendshipRequestViewModel>? FriendshipsReceived { get; set; }
        public ICollection<FriendshipViewModel>? Friendships { get; set; }
        public ICollection<BattleshipGameViewModel>? BattleshipGamesAsPlayer1 { get; set; }
        public ICollection<BattleshipGameViewModel>? BattleshipGamesAsPlayer2 { get; set; }
        public ICollection<AttackViewModel>? Attacks { get; set; }
    }
}
