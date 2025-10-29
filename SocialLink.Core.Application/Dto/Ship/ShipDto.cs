using SocialLink.Core.Application.Dto.BattleshipGame;
using SocialLink.Core.Application.Dto.Coordinate;
using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Domain.Entities;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.Ship
{
    public class ShipDto : BaseDto
    {
        public required string PlayerId { get; set; }
        public UserDto? Player { get; set; }
        public required string GameId { get; set; }
        public BattleshipGameDto? Game { get; set; }
        public ShipType Type { get; set; }
        public List<CoordinateDto>? Coordinates { get; set; } = new List<CoordinateDto>();
    }
}
