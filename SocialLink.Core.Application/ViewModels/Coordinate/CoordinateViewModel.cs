using SocialLink.Core.Application.Dto.Ship;
using SocialLink.Core.Application.ViewModels.Ship;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.Coordinate
{
    public class CoordinateViewModel
    {
        public string? Id { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public required string ShipId { get; set; }
        public ShipViewModel? Ship { get; set; }
    }
}
