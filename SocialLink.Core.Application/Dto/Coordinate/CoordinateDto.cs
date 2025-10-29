using SocialLink.Core.Application.Dto.Ship;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.Coordinate
{
    public class CoordinateDto : BaseDto
    {
        public int X { get; set; }
        public int Y { get; set; }
        public string ShipId { get; set; }
        public ShipDto? Ship { get; set; }
    }
}
