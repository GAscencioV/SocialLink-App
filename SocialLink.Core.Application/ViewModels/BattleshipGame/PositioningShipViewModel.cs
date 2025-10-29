using SocialLink.Core.Application.Enums;
using SocialLink.Core.Application.ViewModels.Coordinate;
using SocialLink.Core.Application.ViewModels.Ship;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.BattleshipGame
{
    public class PositioningShipViewModel
    {
        public required SetShipViewModel Ship { get; set; }
        public required CoordinateViewModel? Coordinate { get; set; }
        public ShipOrientation? Orientation { get; set; }
    }
}
