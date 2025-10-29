using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Application.Dto.BattleshipGame;
using SocialLink.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.Attack
{
    public class AttackDto : BaseDto
    {
        public required string GameId { get; set; }
        public BattleshipGameDto? Game { get; set; }
        public required string AttackerId { get; set; }
        public UserDto? Attacker { get; set; }
        public int AxisX { get; set; }
        public int AxisY { get; set; }
        public bool IsHit { get; set; }
    }
}
