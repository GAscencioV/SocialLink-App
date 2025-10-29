using SocialLink.Core.Domain.Commons;

namespace SocialLink.Core.Domain.Entities
{
    public class Friendship : AuditableBaseEntity
    {
        public required Guid UserAId { get; set; }
        public User? UserA { get; set; }
        public required Guid UserBId { get; set; }
        public User? UserB { get; set; }
    }
}
