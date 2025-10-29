using SocialLink.Core.Domain.Commons;
using SocialLink.Core.Domain.Enums;

namespace SocialLink.Core.Domain.Entities
{
    public class FriendshipRequest : AuditableBaseEntity
    {
        public required Guid SenderId { get; set; }
        public User? Sender { get; set; }
        public required Guid ReceiverId { get; set; }
        public User? Receiver { get; set; }
        public FriendRequestStatus Status { get; set; } = FriendRequestStatus.PENDING;
    }
}
