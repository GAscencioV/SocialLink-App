using SocialLink.Core.Domain.Commons;
using SocialLink.Core.Domain.Enums;

namespace SocialLink.Core.Domain.Entities
{
    public class Post : AuditableBaseEntity
    {
        public required string Content { get; set; }
        public required PostType PostType { get; set; }
        public required string MediaContentUrl { get; set; }
        public required Guid UserId { get; set; }
        public User? User { get; set; }
        public ICollection<Comment>? Comments { get; set; }
        public ICollection<Reaction>? Reactions { get; set; }
    }
}
