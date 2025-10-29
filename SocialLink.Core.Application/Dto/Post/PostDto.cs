using SocialLink.Core.Application.Dto.Comment;
using SocialLink.Core.Application.Dto.Reaction;
using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.Post
{
    public class PostDto : BaseDto
    {
        public DateTime? CreatedAt { get; set; }
        public required string Content { get; set; }
        public required PostType PostType { get; set; }
        public required string MediaContentUrl { get; set; }
        public required string UserId { get; set; }
        public UserDto? User { get; set; }
        public ICollection<CommentDto>? Comments { get; set; }
        public ICollection<ReactionDto>? Reactions { get; set; }
    }
}
