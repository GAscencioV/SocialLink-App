using SocialLink.Core.Domain.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Domain.Entities
{
    public class Attack : AuditableBaseEntity
    {
        public required Guid GameId { get; set; }
        public BattleshipGame? Game { get; set; }
        public required Guid AttackerId { get; set; }
        public User? Attacker { get; set; }
        public int AxisX { get; set; }
        public int AxisY { get; set; }
        public bool IsHit { get; set; }
    }
}
