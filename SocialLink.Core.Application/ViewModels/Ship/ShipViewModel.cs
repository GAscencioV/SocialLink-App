using SocialLink.Core.Application.Dto.BattleshipGame;
using SocialLink.Core.Application.Dto.Coordinate;
using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Application.ViewModels.BattleshipGame;
using SocialLink.Core.Application.ViewModels.Coordinate;
using SocialLink.Core.Application.ViewModels.User;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.Ship
{
    public class ShipViewModel
    {
        public string? Id { get; set; }
        public required string PlayerId { get; set; }
        public UserViewModel? Player { get; set; }
        public required string GameId { get; set; }
        public BattleshipGameViewModel? Game { get; set; }
        public ShipType Type { get; set; }
        public List<CoordinateViewModel>? Coordinates { get; set; }
    }
}
