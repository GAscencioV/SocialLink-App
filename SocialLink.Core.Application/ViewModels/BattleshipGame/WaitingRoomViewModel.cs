using SocialLink.Core.Application.ViewModels.Coordinate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.BattleshipGame
{
    public class WaitingRoomViewModel
    {
        public ICollection<CoordinateViewModel> Coordinates { get; set; } = new List<CoordinateViewModel>();
        public bool AsMyTable { get; set; }
        public string GameId { get; set; } = string.Empty;
        public bool FromResult { get; set; }

    }
}
