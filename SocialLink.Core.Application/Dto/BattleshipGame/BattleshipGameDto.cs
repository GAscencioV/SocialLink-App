using SocialLink.Core.Application.Dto.Attack;
using SocialLink.Core.Application.Dto.Ship;
using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Domain.Entities;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Dto.BattleshipGame
{
    public class BattleshipGameDto : BaseDto
    {
        public DateTime? CreatedAt { get; set; }
        public required string Player1Id { get; set; }
        public UserDto? Player1 { get; set; }
        public required string Player2Id { get; set; }
        public UserDto? Player2 { get; set; }
        public string? WinnerId { get; set; }
        public UserDto? Winner { get; set; }
        public required string CurrentTurnPlayerId { get; set; } = string.Empty;
        public required GameStatus Status { get; set; }
        public DateTime? FinishedAt { get; set; }
        public ICollection<ShipDto>? Ships { get; set; }
        public ICollection<AttackDto>? Attacks { get; set; }
    }
}
