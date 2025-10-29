using SocialLink.Core.Application.ViewModels.User;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.Post
{
    public class PostViewModel
    {
        public DateTime CreatedAt { get; set; }
        public required string Id { get; set; }
        public required string Content { get; set; }
        public required PostType PostType { get; set; }
        public required string MediaContentUrl { get; set; }
        public required string UserId { get; set; }
        public UserViewModel? User { get; set; }
        //public ICollection<Comment>? Comments { get; set; }
        //public ICollection<Reaction>? Reactions { get; set; }
    }
}
