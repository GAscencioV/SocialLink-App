using SocialLink.Core.Application.Dto.Post;
using SocialLink.Core.Application.Dto.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.Comment
{
    public class CommentDto : BaseDto
    {
        public required string Text { get; set; }
        public required Guid UserId { get; set; }
        public UserDto? User { get; set; }
        public required Guid PostId { get; set; }
        public PostDto? Post { get; set; }
        public Guid? ParentCommentId { get; set; }
        public CommentDto? ParentComment { get; set; }
        public ICollection<CommentDto>? Replies { get; set; }
    }
}
