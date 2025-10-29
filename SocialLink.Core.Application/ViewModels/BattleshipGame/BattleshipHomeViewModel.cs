using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.BattleshipGame
{
    public class BattleshipHomeViewModel
    {
        public string CurrentUserId { get; set; } = string.Empty;
        public ICollection<BattleshipGameViewModel> MatchInProgress { get; set; } = new List<BattleshipGameViewModel>();
        public ICollection<BattleshipGameViewModel> MatchHistory { get; set; } = new List<BattleshipGameViewModel>();
    }
}
