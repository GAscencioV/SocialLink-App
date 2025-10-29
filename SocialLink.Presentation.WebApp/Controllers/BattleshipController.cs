using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.Attack;
using SocialLink.Core.Application.Dto.BattleshipGame;
using SocialLink.Core.Application.Dto.Coordinate;
using SocialLink.Core.Application.Dto.Ship;
using SocialLink.Core.Application.Enums;
using SocialLink.Core.Application.Extensions;
using SocialLink.Core.Application.Helpers;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Application.ViewModels.Attack;
using SocialLink.Core.Application.ViewModels.BattleshipGame;
using SocialLink.Core.Application.ViewModels.Coordinate;
using SocialLink.Core.Application.ViewModels.Ship;
using SocialLink.Core.Application.ViewModels.User;
using SocialLink.Core.Domain.Entities;
using SocialLink.Core.Domain.Enums;
using SocialLink.Infrastructure.Identity.Entity;
using System.Threading.Tasks;

namespace SocialLink.Presentation.WebApp.Controllers
{
    [Authorize]
    public class BattleshipController : Controller
    {
        private readonly IBattleshipGameService _battleshipGameService;
        private readonly IFriendshipService _friendshipService;
        private readonly IUserService _userService;
        private readonly IShipService _shipService;
        private readonly ICoordinateService _coordinateService;
        private readonly IAttackService _attackService;
        private readonly IPositioningSession _positioningSession;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        public BattleshipController(IBattleshipGameService battleshipGameService, IMapper mapper, UserManager<ApplicationUser> userManager, IFriendshipService friendshipService, IUserService userService, IPositioningSession positioningSession, IShipService shipService, ICoordinateService coordinateService, IAttackService attackService)
        {
            _battleshipGameService = battleshipGameService;
            _mapper = mapper;
            _userManager = userManager;
            _friendshipService = friendshipService;
            _userService = userService;
            _positioningSession = positioningSession;
            _shipService = shipService;
            _coordinateService = coordinateService;
            _attackService = attackService;
        }
        // GET: BattleshipController
        public async Task<IActionResult> Index(string? message = null)
        {
            ViewBag.Message = message;
            var user = await _userManager.GetUserAsync(User);
            var result = await _battleshipGameService.GetAllMyRelated(user.Id);
            var gameList = _mapper.Map<List<BattleshipGameViewModel>>(result.Value);
            BattleshipHomeViewModel viewModel = new()
            {
                CurrentUserId = user.Id,
                MatchHistory = gameList.Where(g => g.Status == GameStatus.FINISHED).ToList(),
                MatchInProgress = gameList.Where(g => g.Status == GameStatus.IN_PROGRESS || g.Status == GameStatus.POSITIONING).ToList()
            };
            return View(viewModel);
        }

        // GET: BattleshipController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: BattleshipController/Create
        public async Task<IActionResult> Create(string? filter = null)
        {
            var activeUsersId = _userManager.Users.Where(u => u.EmailConfirmed).Select(u => u.Id).ToList();
            var user = await _userManager.GetUserAsync(User);
            var opponentsId = await _battleshipGameService.GetAllOpponentsIdByUserId(user.Id);
            var result = await _userService.GetAllFriendsByUserId(user.Id, filter, activeUsersId, opponentsId.Value);
            return View(_mapper.Map<List<UserViewModel>>(result.Value));
        }

        // POST: BattleshipController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateGame(string userId)
        {
            var user = await _userManager.GetUserAsync(User);
            try
            {
                if (userId == null)
                {
                    ViewBag.Message = "Must to select an User";
                    var userResult = await _userService.GetAllFriendsByUserId(user.Id);
                    return View("Create", _mapper.Map<List<UserViewModel>>(userResult.Value));
                }

                BattleshipGameDto dtoToCreate = new()
                {
                    Player1Id = user.Id,
                    Player2Id = userId,
                    CurrentTurnPlayerId = string.Empty,
                    Status = GameStatus.POSITIONING,
                };

                var result = await _battleshipGameService.CreateAsync(dtoToCreate);

                if (result.IsFailure)
                {
                    ViewBag.Message = result.Error.Description;
                    var userResult = await _userService.GetAllFriendsByUserId(user.Id);
                    return View("Create", _mapper.Map<List<UserViewModel>>(userResult.Value));
                }

                return RedirectToRoute(new { controller = "Battleship", action = "Start", id = result.Value.Id });
            }
            catch (Exception e)
            {
                ViewBag.Message = e.Message;
                var userResult = await _userService.GetAllFriendsByUserId(user.Id);
                return View("Create", _mapper.Map<List<UserViewModel>>(userResult.Value));
            }
        }

        // GET: BattleshipController/Edit/5
        public async Task<IActionResult> Start(string id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var user = await _userManager.GetUserAsync(User);

            var gameResult = await _battleshipGameService.GetByIdAsync(id);

            if (gameResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = gameResult.Error!.Description });
            if (gameResult.Value!.Status == GameStatus.IN_PROGRESS) return RedirectToRoute(new { controller = "Battleship", action = "Attack", id = gameResult.Value.Id });

            var missingShipResult = await _battleshipGameService.MissingBattleShip(user.Id, id);

            if (missingShipResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = gameResult.Error.Description });
            if (missingShipResult.Value!.Count == 0) return RedirectToRoute(new { controller = "Battleship", action = "SecondFase", id = gameResult.Value.Id });

            SetShipViewModel viewModel = new()
            {
                GameId = gameResult.Value.Id,
                PlayerId = user.Id,                
            };
            ViewBag.ShipTypesMissing = missingShipResult.Value;
            return View("SelectShip", viewModel);
        }

        // GET: BattleshipController/Edit/5
        public async Task<IActionResult> SetShip(SetShipViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                var missingShipResult = await _battleshipGameService.MissingBattleShip(viewModel.PlayerId, viewModel.GameId);
                ViewBag.ShipTypesMissing = missingShipResult.Value;
                ViewBag.Message = "Must to select a ship type";
                return View("SelectShip", viewModel);
            }

            PositioningShipViewModel positioningShipViewModel = new()
            {
                Ship = viewModel,
                Coordinate = null
            };

            HttpContext.Session.Set<PositioningShipViewModel>("PositioningShip", positioningShipViewModel);

            return RedirectToAction(nameof(SelectCoordinate));
        }

        // GET: BattleshipController/Edit/5
        public async Task<IActionResult> SelectCoordinate(string? message = null)
        {
            var positioningShip = _positioningSession.GetPositioningSession();
            var allMyShips = await _shipService.GetAllMyShipsByGameId(positioningShip.Ship.PlayerId, positioningShip.Ship.GameId);
            var coordinateList = allMyShips.Value.SelectMany(s => s.Coordinates).ToList();
            var viewModel = _mapper.Map<List<CoordinateViewModel>>(coordinateList);
            ViewBag.Message = message;
            return View(viewModel);
        }

        // GET: BattleshipController/Edit/5
        public IActionResult SetDirection(int AxisX, int AxisY)
        {
            if (AxisX < 0 || AxisY < 0)
            {
                return RedirectToAction(nameof(SelectCoordinate));
            }

            var positioningShip = _positioningSession.GetPositioningSession();

            positioningShip.Coordinate = new CoordinateViewModel()
            {
                ShipId = string.Empty,
                X = AxisX,
                Y = AxisY
            };

            HttpContext.Session.Set<PositioningShipViewModel>("PositioningShip", positioningShip);

            return View("SelectDirection");
        }

        // GET: BattleshipController/Edit/5
        public async Task<IActionResult> SetOrientation(ShipOrientation orientation)
        {
            if (orientation == null) return RedirectToAction(nameof(SelectCoordinate), new {message = "Must to select an orientation." });

            var positioningShip = _positioningSession.GetPositioningSession();

            var allMyShips = await _shipService.GetAllMyShipsByGameId(positioningShip.Ship.PlayerId, positioningShip.Ship.GameId);

            var occupedCoordinateList = allMyShips.Value.SelectMany(s => s.Coordinates).ToList();
            var coordinateDto = _mapper.Map<CoordinateDto>(positioningShip.Coordinate);
            var shipDto = _mapper.Map<ShipDto>(positioningShip.Ship);

            var validationResult = await _battleshipGameService.ValidateCoordinate(coordinateDto, shipDto, orientation, occupedCoordinateList);

            if (validationResult.IsFailure) return RedirectToAction(nameof(SelectCoordinate), new { message = validationResult.Error.Description });

            shipDto.Coordinates.AddRange(coordinateDto.TransformBySizeAndOrientation(shipDto.Type, orientation));
            var createDtoResult = await _shipService.CreateAsync(shipDto);

            return RedirectToAction(nameof(Start),new {id = shipDto.GameId });
        }

        // GET: BattleshipController/Edit/5
        public async Task<IActionResult> SecondFase(string id)
        {
            var user = await _userManager.GetUserAsync(User);
            var gameResult = await _battleshipGameService.GetByIdAsync(id);

            if (gameResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = gameResult.Error!.Description });
            if (gameResult.Value!.Status == GameStatus.IN_PROGRESS) return RedirectToRoute(new { controller = "Battleship", action = "Attack", id = gameResult.Value.Id });

            var opponentUserId = gameResult.Value.Player1Id.ToLower() != user.Id.ToLower() ? gameResult.Value.Player1Id : gameResult.Value.Player2Id;
            var missingShipResult = await _battleshipGameService.MissingBattleShip(user.Id, id);
            var opponentMissingShipResult = await _battleshipGameService.MissingBattleShip(opponentUserId, id);


            if (missingShipResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = gameResult.Error.Description });
            if (opponentMissingShipResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = gameResult.Error.Description });
            if (missingShipResult.Value!.Count != 0) return RedirectToRoute(new { controller = "Battleship", action = "Start", id = gameResult.Value.Id });
            if (opponentMissingShipResult.Value!.Count != 0) return RedirectToRoute(new { controller = "Battleship", action = "WaitingRoom", id = gameResult.Value.Id });

            gameResult.Value.Status = GameStatus.IN_PROGRESS;
            gameResult.Value.CurrentTurnPlayerId = gameResult.Value.Player1Id;
            var updateGameResult = await _battleshipGameService.UpdateAsync(gameResult.Value);

            if (updateGameResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = gameResult.Error.Description });

            return RedirectToAction(nameof(Attack), new { id = gameResult.Value.Id }); ;
        }


        // GET: BattleshipController/Edit/5
        public async Task<IActionResult> WaitingRoom(string id, bool? fromResult = false)
        {
            
            var user = await _userManager.GetUserAsync(User);
            var gameResult = await _battleshipGameService.GetByIdAsync(id);
            var allMyShips = await _shipService.GetAllMyShipsByGameId(user.Id, id);
            var coordinateList = allMyShips.Value.SelectMany(s => s.Coordinates).ToList();
            WaitingRoomViewModel viewModel = new()
            {
                Coordinates = _mapper.Map<List<CoordinateViewModel>>(coordinateList),
                AsMyTable = gameResult.Value.Status != GameStatus.POSITIONING,
                GameId = id,
                FromResult = (bool)fromResult
            };
                
            return View(viewModel);
        }

        // GET: BattleshipController/Edit/5
        public async Task<IActionResult> Attack(string id)
        {
            var user = await _userManager.GetUserAsync(User);
            var gameResult = await _battleshipGameService.GetByIdAsync(id);
            if (gameResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = gameResult.Error.Description });            

            var attackResult = await _attackService.GetAllMyByGameId(user.Id, id);
            if (attackResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = attackResult.Error.Description });
            if (attackResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = attackResult.Error.Description });

            var MySuccessfulAttacks = attackResult.Value.Where(a => a.IsHit).ToList();

            var destroyedShips = await _shipService.GetAllMyDestroyed(user.Id, gameResult.Value.Id, MySuccessfulAttacks);

            BattleshipAttackViewModel viewModel = new()
            {
                Attacks = _mapper.Map<ICollection<AttackViewModel>>(attackResult.Value),
                DestroyedShips = _mapper.Map<ICollection<ShipViewModel>>(destroyedShips.Value),
                IsMyTurn = user.Id.ToLower() == gameResult.Value.CurrentTurnPlayerId.ToLower(),
                GameId = id
            };

            return View(viewModel);
        }

        // GET: BattleshipController/Edit/5
        public async Task<IActionResult> SetAttack(int AxisX, int AxisY,string gameId)
        {
            var user = await _userManager.GetUserAsync(User);
            var gameResult = await _battleshipGameService.GetByIdAsync(gameId);
            if (gameResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = gameResult.Error.Description });
            if(gameResult.Value.CurrentTurnPlayerId.ToLower() != user.Id.ToLower()) return RedirectToRoute(new { controller = "Battleship", action = "Attack", id = gameId, message = "Hold on! You can’t attack until your opponent finishes their turn." });
            if(gameResult.Value.Status != GameStatus.IN_PROGRESS) return RedirectToRoute(new { controller = "Battleship", action = "Start", id = gameId });

            var isHit = await _shipService.IsThisAHit(user.Id, gameId, AxisX, AxisY);

            AttackDto attackDto = new()
            {
                AttackerId = user.Id,
                GameId = gameId,
                AxisX = AxisX,
                AxisY = AxisY,
                IsHit = isHit.Value
            };

            var result = await _attackService.CreateAsync(attackDto);

            if (result.IsFailure)
            {
                ViewBag.Message = result.Error.Description;
                return RedirectToAction(nameof(Attack), new { id = gameId });
            }

            var attackResult = await _attackService.GetAllMyByGameId(user.Id, gameId);
            var MySuccessfulAttacks = attackResult.Value.Where(a => a.IsHit).ToList();

            string opponentId = gameResult.Value.Player1Id.ToLower() != user.Id.ToLower() ? gameResult.Value.Player1Id : gameResult.Value.Player2Id;
            var AreAllShipDestroyed = await _shipService.AreAllShipsDestroyed(user.Id, opponentId, gameId, MySuccessfulAttacks);

            if (AreAllShipDestroyed.Value) return RedirectToAction(nameof(SetWinner), new {userId = user.Id, gameId });

            return RedirectToAction(nameof(ChangePlayerIsTurn), new { id = gameId });
        }

        // GET: BattleshipController/Edit/5
        public async Task<IActionResult> ChangePlayerIsTurn(string id)
        {
            var user = await _userManager.GetUserAsync(User);
            var result = await _battleshipGameService.GetByIdAsync(id);
            if (result.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = result.Error.Description });

            result.Value.CurrentTurnPlayerId = result.Value.CurrentTurnPlayerId.ToLower() == result.Value.Player1Id.ToLower() ? result.Value.Player2Id : result.Value.Player1Id;

            var updateResult = await _battleshipGameService.UpdateAsync(result.Value);

            if (updateResult.IsFailure)
            {
                ViewBag.Message = result.Error.Description;
            }

            return RedirectToAction(nameof(Attack), new { id });
        }

        // GET: BattleshipController/Edit/5
        public async Task<ActionResult> SetWinner(string userId, string gameId)
        {
            var result = await _battleshipGameService.GetByIdAsync(gameId);
            if (result.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = result.Error.Description });

            result.Value.CurrentTurnPlayerId = string.Empty;
            result.Value.FinishedAt = DateTime.Now;
            result.Value.WinnerId = userId;
            result.Value.Status = GameStatus.FINISHED;

            var updateResult = await _battleshipGameService.UpdateAsync(result.Value);

            if (updateResult.IsFailure)
            {
                ViewBag.Message = result.Error.Description;
            }

            return View("Winner");
        }

        // GET: BattleshipController/Edit/5
        public IActionResult Surrender(string gameId)
        {
            return View(model:gameId);
        }

        // POST: BattleshipController/Edit/5
        [HttpPost]
        public async Task<IActionResult> SetSurrender(string gameId)
        {
            var user = await _userManager.GetUserAsync(User);

            var gameResult = await _battleshipGameService.GetByIdAsync(gameId);
            if (gameResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = gameResult.Error.Description });

            var opponentId = gameResult.Value.Player1Id.ToLower() != user.Id.ToLower() ? gameResult.Value.Player1Id : gameResult.Value.Player2Id;

            gameResult.Value.CurrentTurnPlayerId = string.Empty;
            gameResult.Value.FinishedAt = DateTime.Now;
            gameResult.Value.WinnerId = opponentId;
            gameResult.Value.Status = GameStatus.FINISHED;

            var updateResult = await _battleshipGameService.UpdateAsync(gameResult.Value);

            if (updateResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = updateResult.Error.Description });

            return RedirectToAction("Index");
        }

        // GET: BattleshipController/Edit/5
        public async Task<IActionResult> Results(string gameId, bool? showOpponent = false)
        {
            var user = await _userManager.GetUserAsync(User);
            var gameResult = await _battleshipGameService.GetByIdAsync(gameId);
            if (gameResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = gameResult.Error.Description });

            var opponentId = gameResult.Value.Player1Id.ToLower() != user.Id.ToLower() ? gameResult.Value.Player1Id : gameResult.Value.Player2Id;

            var userToShow = (bool)showOpponent ? opponentId : user.Id;

            var attackResult = await _attackService.GetAllMyByGameId(userToShow, gameId);
            if (attackResult.IsFailure) return RedirectToRoute(new { controller = "Battleship", action = "Index", message = attackResult.Error.Description });

            var successfulAttacks = attackResult.Value.Where(a => a.IsHit).ToList();

            BattleshipResultsViewModel viewModel = new()
            {
                Attacks = _mapper.Map<ICollection<AttackViewModel>>(attackResult.Value),
                GameId = gameId
            };

            return View(viewModel);
        }
    }
}
