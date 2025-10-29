using SocialLink.Core.Application.ViewModels.BattleshipGame;
using SocialLink.Core.Application.ViewModels.User;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.Ship
{
    public class SetShipViewModel
    {
        public string? Id { get; set; }
        [Required(ErrorMessage = "Must to provide a PlayerID")]
        public required string PlayerId { get; set; }
        [Required(ErrorMessage = "Must to provide a GameID")]
        public required string GameId { get; set; }
        [Required(ErrorMessage = "Must to select a Ship type")]
        public ShipType? Type { get; set; } = null;
    }
}
