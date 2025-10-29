using AutoMapper;
using SocialLink.Core.Application.Commons.Error;
using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.BattleshipGame;
using SocialLink.Core.Application.Dto.Coordinate;
using SocialLink.Core.Application.Dto.FriendshipRequest;
using SocialLink.Core.Application.Dto.Ship;
using SocialLink.Core.Application.Enums;
using SocialLink.Core.Application.Extensions;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Domain.Entities;
using SocialLink.Core.Domain.Enums;
using SocialLink.Core.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Services
{
    public class BattleshipGameService : BaseService<BattleshipGameDto, BattleshipGame>, IBattleshipGameService
    {
        private readonly IBattleshipGameRepository _battleshipGameRepository;
        private readonly IShipRepository _shipRepository;
        private readonly IMapper _mapper;

        public BattleshipGameService(IBattleshipGameRepository repository, IMapper mapper, IShipRepository shipRepository) : base(repository, mapper)
        {
            _battleshipGameRepository = repository;
            _mapper = mapper;
            _shipRepository = shipRepository;
        }

        public async Task<Result<ICollection<BattleshipGameDto>>> GetAllMyRelated(string id)
        {
            var entityList = await _battleshipGameRepository.GetAsync(
                u => u.Player1Id == Guid.Parse(id)  || u.Player2Id == Guid.Parse(id),
                orderBy: null,
                new List<Expression<Func<BattleshipGame, object>>>
                {
                    p => p.Player1,
                    p => p.Player2,
                });

            var dtoList = _mapper.Map<List<BattleshipGameDto>>(entityList.ToList());

            return Result<ICollection<BattleshipGameDto>>.Success(dtoList);
        }

        public async Task<Result<ICollection<string>>> GetAllOpponentsIdByUserId(string userId)
        {
            List<string> opponentsId = new List<string>();
            var entityList = await _battleshipGameRepository
                .GetAsync(u => (u.Player1Id == Guid.Parse(userId) || u.Player2Id == Guid.Parse(userId)) && u.Status != GameStatus.FINISHED);

            foreach (var item in entityList)
            {
                var opponentId = item.Player1Id != Guid.Parse(userId) ? item.Player1Id : item.Player2Id;
                opponentsId.Add(opponentId.ToString());
            }

            return Result<ICollection<string>>.Success(opponentsId);
        }

        public async Task<Result<ICollection<ShipType>>> MissingBattleShip(string userId, string gameId)
        {
            List<ShipType> ships = new() {ShipType.SIZE2, ShipType.SIZE3, ShipType.SIZE3, ShipType.SIZE4, ShipType.SIZE5 };

            var allUserShips = await _shipRepository.GetAsync(s => s.PlayerId == Guid.Parse(userId) && s.GameId == Guid.Parse(gameId));

            if (allUserShips.Count != 0)
            {
                foreach (var ship in allUserShips)
                {
                    ships.Remove(ship.Type);
                }
            }

            return Result<ICollection<ShipType>>.Success(ships);
        }

        public async Task<Result> ValidateCoordinate(CoordinateDto coordinate, ShipDto ship, ShipOrientation orientation, ICollection<CoordinateDto> occupedCoordinates)
        {
            if (IsInvalidPlacement((int)ship.Type, orientation, coordinate)) return Result.Failure(BattleshipError.InvalidPlacement);

            if (IsOverlapping(coordinate, ship, orientation, occupedCoordinates)) return Result.Failure(BattleshipError.OverlapDetected);

            return Result.Success();
        }

        private bool IsInvalidPlacement(int shipSize, ShipOrientation shipOrientation, CoordinateDto coordinate)
        {
            shipSize -= 1;
            int axisX = shipOrientation switch
            {
                ShipOrientation.LEFT => coordinate.X - shipSize,
                ShipOrientation.RIGHT => coordinate.X + shipSize,
                _ => coordinate.X
            };

            int axisY = shipOrientation switch
            {
                ShipOrientation.UP => coordinate.Y - shipSize,
                ShipOrientation.DOWN=> coordinate.Y + shipSize,
                _ => coordinate.Y
            };

            return (axisX < 0 || axisX > 11) || (axisY < 0 || axisY > 11);
        }

        private bool IsOverlapping(CoordinateDto coordinate, ShipDto ship, ShipOrientation orientation, ICollection<CoordinateDto> occupedCoordinates)
        {
            bool isOverlapping = false;

            var newCoordinates = coordinate.TransformBySizeAndOrientation(ship.Type, orientation);

            foreach (var item in newCoordinates)
            {
                bool isOccuped = occupedCoordinates.Where(c => c.X == item.X && c.Y == item.Y).Any();
                isOverlapping = isOverlapping || isOccuped;
            }

            return isOverlapping;
        }
    }
}
