using SocialLink.Core.Application.ViewModels.Attack;
using SocialLink.Core.Application.ViewModels.Ship;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.BattleshipGame
{
    public class BattleshipAttackViewModel
    {
        public ICollection<AttackViewModel> Attacks { get; set; }
        public bool IsMyTurn { get; set; }
        public string GameId { get; set; } = string.Empty;
        public ICollection<ShipViewModel> DestroyedShips { get; set; }
    }
}
