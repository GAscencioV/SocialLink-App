using SocialLink.Core.Application.Dto.Attack;
using SocialLink.Core.Application.Dto.BattleshipGame;
using SocialLink.Core.Application.Dto.Comment;
using SocialLink.Core.Application.Dto.Friendship;
using SocialLink.Core.Application.Dto.FriendshipRequest;
using SocialLink.Core.Application.Dto.Post;
using SocialLink.Core.Application.Dto.Reaction;
using SocialLink.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.User
{
    public class UserDto : BaseDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Username { get; set; }
        public required string Phone { get; set; }
        public required string ProfileImage { get; set; }
        public ICollection<PostDto>? Posts { get; set; }
        public ICollection<CommentDto>? Comments { get; set; }
        public ICollection<ReactionDto>? Reactions { get; set; }
        public ICollection<FriendshipRequestDto>? FriendshipsSent { get; set; }
        public ICollection<FriendshipRequestDto>? FriendshipsReceived { get; set; }
        public ICollection<FriendshipDto>? Friendships { get; set; }
        public ICollection<BattleshipGameDto>? BattleshipGamesAsPlayer1 { get; set; }
        public ICollection<BattleshipGameDto>? BattleshipGamesAsPlayer2 { get; set; }
        public ICollection<AttackDto>? Attacks { get; set; }

    }
}
