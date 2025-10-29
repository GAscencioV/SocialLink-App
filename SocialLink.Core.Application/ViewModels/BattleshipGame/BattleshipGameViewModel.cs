using SocialLink.Core.Application.Dto.Attack;
using SocialLink.Core.Application.Dto.Ship;
using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Application.ViewModels.Attack;
using SocialLink.Core.Application.ViewModels.Ship;
using SocialLink.Core.Application.ViewModels.User;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.BattleshipGame
{
    public class BattleshipGameViewModel
    {
        public DateTime? CreatedAt { get; set; }
        public string? Id { get; set; }
        public required string Player1Id { get; set; }
        public UserViewModel? Player1 { get; set; }
        public required string Player2Id { get; set; }
        public UserViewModel? Player2 { get; set; }
        public string? WinnerId { get; set; }
        public UserViewModel? Winner { get; set; }
        public required string CurrentTurnPlayerId { get; set; } = string.Empty;
        public required GameStatus Status { get; set; }
        public DateTime? FinishedAt { get; set; }
        public ICollection<ShipViewModel>? Ships { get; set; }
        public ICollection<AttackViewModel>? Attacks { get; set; }
    }
}
