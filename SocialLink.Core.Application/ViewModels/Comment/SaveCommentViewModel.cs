using SocialLink.Core.Application.Dto.Comment;
using SocialLink.Core.Application.Dto.Post;
using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Application.ViewModels.Post;
using SocialLink.Core.Application.ViewModels.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.Comment
{
    public class SaveCommentViewModel
    {
        public string? Id { get; set; }
        public required string Text { get; set; }
        public required string UserId { get; set; }
        public required string PostId { get; set; }
        public string? ParentCommentId { get; set; }
    }
}
