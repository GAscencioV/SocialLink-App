using SocialLink.Core.Domain.Commons;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Domain.Entities
{
    public class Ship : AuditableBaseEntity
    {
        public Guid PlayerId { get; set; }
        public User? Player { get; set; }
        public Guid GameId { get; set; }
        public BattleshipGame? Game { get; set; }
        public ShipType Type { get; set; }
        public List<Coordinate>? Coordinates { get; set; }
    }
}
