using SocialLink.Core.Application.Dto.Post;
using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.Reaction
{
    public class ReactionDto : BaseDto
    {
        public ReactionType ReactionType { get; set; }
        public required string UserId { get; set; }
        public UserDto? User { get; set; }
        public required string PostId { get; set; }
        public PostDto? Post { get; set; }
    }
}
