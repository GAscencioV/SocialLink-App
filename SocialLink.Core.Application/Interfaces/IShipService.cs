using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.Attack;
using SocialLink.Core.Application.Dto.Ship;
using SocialLink.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Interfaces
{
    public interface IShipService : IBaseService<ShipDto, Ship>
    {
        Task<Result<ICollection<ShipDto>>> GetAllMyShipsByGameId(string userId, string gameId);
        Task<Result<ICollection<ShipDto>>> GetAllMyDestroyed(string userId, string gameId, ICollection<AttackDto> attacks);
        Task<Result<bool>> AreAllShipsDestroyed(string userId, string opponentId, string gameId, ICollection<AttackDto> attacks);
        Task<Result<bool>> IsThisAHit(string rivalId, string gameId, int axisX, int axisY);
    }
}
