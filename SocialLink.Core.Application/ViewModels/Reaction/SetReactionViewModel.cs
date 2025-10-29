using SocialLink.Core.Application.ViewModels.Post;
using SocialLink.Core.Application.ViewModels.User;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.Reaction
{
    public class SetReactionViewModel
    {
        public string? Id { get; set; }
        public ReactionType ReactionType { get; set; }
        public required string UserId { get; set; }
        public required string PostId { get; set; }
    }
}
