using AutoMapper;
using SocialLink.Core.Application.Commons.Error;
using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.Attack;
using SocialLink.Core.Application.Dto.Ship;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Domain.Entities;
using SocialLink.Core.Domain.Interfaces;

namespace SocialLink.Core.Application.Services
{
    public class ShipService : BaseService<ShipDto, Ship>, IShipService
    {
        private readonly IShipRepository _shipRepository;
        private readonly IMapper _mapper;

        public ShipService(IShipRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _shipRepository = repository;
            _mapper = mapper;
        }

        public async Task<Result<bool>> AreAllShipsDestroyed(string userId, string opponentId, string gameId, ICollection<AttackDto> attacks)
        {
            var allOpponentShips = await GetAllMyShipsByGameId(opponentId, gameId);
            var allDestroyedShips = await GetAllMyDestroyed(userId, gameId, attacks);
            var allDestroyedShipsId = allDestroyedShips.Value.Select(s => s.Id.ToLower()).ToList();
            bool result = true;

            foreach (var ship in allOpponentShips.Value)
            {
                result &= allDestroyedShipsId.Contains(ship.Id.ToLower());
            }

            return Result<bool>.Success(result);
        }

        public async Task<Result<ICollection<ShipDto>>> GetAllMyDestroyed(string userId, string gameId, ICollection<AttackDto> attacks)
        {
            List<Ship> shipsDestroyed = new List<Ship>();
            var entityList = await _shipRepository
                .GetAsync(s => s.PlayerId != Guid.Parse(userId) && s.GameId == Guid.Parse(gameId), includeString: "Coordinates");

            foreach (var ship in entityList)
            {
                bool areAllCoordinatesHits = true;
                foreach (var coordinate in ship.Coordinates)
                {
                    var isHit = attacks.Any(a => a.AxisX == coordinate.X && a.AxisY == coordinate.Y);
                    areAllCoordinatesHits &= isHit;
                }
                if (areAllCoordinatesHits) shipsDestroyed.Add(ship);
            }

            var dtoList = _mapper.Map<List<ShipDto>>(shipsDestroyed);

            return Result<ICollection<ShipDto>>.Success(dtoList);
        }

        public async Task<Result<ICollection<ShipDto>>> GetAllMyShipsByGameId(string userId, string gameId)
        {
            var entityList = await _shipRepository
                .GetAsync(s => s.PlayerId == Guid.Parse(userId) && s.GameId == Guid.Parse(gameId), includeString: "Coordinates");

            var dtoList = _mapper.Map<List<ShipDto>>(entityList.ToList());

            return Result<ICollection<ShipDto>>.Success(dtoList);
        }



        public async Task<Result<bool>> IsThisAHit(string rivalId, string gameId, int axisX, int axisY)
        {
            var entityList = await _shipRepository.GetAsync(s => s.PlayerId != Guid.Parse(rivalId) && s.GameId == Guid.Parse(gameId), includeString: "Coordinates");

            var isThisAHit = entityList.SelectMany(s => s.Coordinates.Where(c => c.X == axisX && c.Y == axisY)).Any();

            return Result<bool>.Success(isThisAHit);
        }
    }
}
