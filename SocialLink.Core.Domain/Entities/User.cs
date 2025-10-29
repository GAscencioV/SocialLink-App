using SocialLink.Core.Domain.Commons;
using System.Collections.ObjectModel;

namespace SocialLink.Core.Domain.Entities
{
    public class User : AuditableBaseEntity
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Username { get; set; }
        public required string Phone { get; set; }
        public required string ProfileImage { get; set; }
        public ICollection<Post>? Posts { get; set; }
        public ICollection<Comment>? Comments { get; set; }
        public ICollection<Reaction>? Reactions { get; set; }
        public ICollection<FriendshipRequest>? FriendshipsSent { get; set; }
        public ICollection<FriendshipRequest>? FriendshipsReceived { get; set; }
        public ICollection<Friendship>? FriendshipsAsUserA { get; set; }
        public ICollection<Friendship>? FriendshipsAsUserB { get; set; }
        public ICollection<BattleshipGame>? BattleshipGamesAsPlayer1 { get; set; }
        public ICollection<BattleshipGame>? BattleshipGamesAsPlayer2 { get; set; }
        public ICollection<Attack>? Attacks { get; set; }
        public ICollection<Friendship>? Friendships => (FriendshipsAsUserA ?? Enumerable.Empty<Friendship>()).Concat(FriendshipsAsUserB ?? Enumerable.Empty<Friendship>()).ToList();
    }
}
