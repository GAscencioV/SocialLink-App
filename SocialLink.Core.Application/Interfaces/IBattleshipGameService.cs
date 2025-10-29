using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.BattleshipGame;
using SocialLink.Core.Application.Dto.Coordinate;
using SocialLink.Core.Application.Dto.FriendshipRequest;
using SocialLink.Core.Application.Dto.Ship;
using SocialLink.Core.Application.Enums;
using SocialLink.Core.Domain.Entities;
using SocialLink.Core.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Interfaces
{
    public interface IBattleshipGameService : IBaseService<BattleshipGameDto, BattleshipGame>
    {
        Task<Result<ICollection<BattleshipGameDto>>> GetAllMyRelated(string id);
        Task<Result<ICollection<ShipType>>> MissingBattleShip(string userId, string gameId);
        Task<Result<ICollection<string>>> GetAllOpponentsIdByUserId(string userId);
        Task<Result> ValidateCoordinate(CoordinateDto coordinate, ShipDto ship, ShipOrientation orientation, ICollection<CoordinateDto> occupedCoordinates);

    }
}
