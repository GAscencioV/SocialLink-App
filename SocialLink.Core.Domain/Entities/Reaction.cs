using SocialLink.Core.Domain.Commons;
using SocialLink.Core.Domain.Enums;

namespace SocialLink.Core.Domain.Entities
{
    public class Reaction : AuditableBaseEntity
    {
        public ReactionType ReactionType { get; set; }
        public required Guid UserId { get; set; }
        public User? User { get; set; }
        public required Guid PostId { get; set; }
        public Post? Post { get; set; }
    }
}
