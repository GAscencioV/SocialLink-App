using SocialLink.Core.Domain.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Domain.Entities
{
    public class Coordinate : AuditableBaseEntity
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Guid ShipId { get; set; }
        public Ship? Ship { get; set; }
    }
}
