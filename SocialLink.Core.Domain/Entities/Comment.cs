using SocialLink.Core.Domain.Commons;

namespace SocialLink.Core.Domain.Entities
{
    public class Comment : AuditableBaseEntity
    {
        public required string Text { get; set; }
        public required Guid UserId { get; set; }
        public User? User { get; set; }
        public required Guid PostId { get; set; }
        public Post? Post { get; set; }
        public Guid? ParentCommentId { get; set; }
        public Comment? ParentComment { get; set; }
        public ICollection<Comment>? Replies { get; set; }
    }
}
