using SocialLink.Core.Application.Dto.BattleshipGame;
using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Application.ViewModels.BattleshipGame;
using SocialLink.Core.Application.ViewModels.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.Attack
{
    public class AttackViewModel
    {
        public string? Id { get; set; }
        public required string GameId { get; set; }
        public BattleshipGameViewModel? Game { get; set; }
        public required string AttackerId { get; set; }
        public UserViewModel? Attacker { get; set; }
        public int AxisX { get; set; }
        public int AxisY { get; set; }
        public bool IsHit { get; set; }
    }
}
