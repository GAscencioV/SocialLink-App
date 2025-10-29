using SocialLink.Core.Application.Dto.Comment;
using SocialLink.Core.Application.ViewModels.Post;
using SocialLink.Core.Application.ViewModels.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.Comment
{
    public class CommentViewModel
    {
        public string? Id { get; set; }
        public required string Text { get; set; }
        public required string UserId { get; set; }
        public UserViewModel? User { get; set; }
        public required string PostId { get; set; }
        public PostViewModel? Post { get; set; }
        public string? ParentCommentId { get; set; }
        public CommentViewModel? ParentComment { get; set; }
        public ICollection<CommentViewModel>? Replies { get; set; }
    }
}
