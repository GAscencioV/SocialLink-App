using SocialLink.Core.Domain.Commons;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Domain.Entities
{
    public class BattleshipGame : AuditableBaseEntity
    {
        public required Guid Player1Id { get; set; }
        public User? Player1 { get; set; }
        public required Guid Player2Id { get; set; }
        public User? Player2 { get; set; }
        public Guid? WinnerId { get; set; }
        public User? Winner { get; set; }
        public required string CurrentTurnPlayerId { get; set; } = string.Empty;
        public required GameStatus Status { get; set; }
        public DateTime? FinishedAt { get; set; }
        public ICollection<Ship>? Ships { get; set; }
        public ICollection<Attack>? Attacks { get; set; }
    }
}
