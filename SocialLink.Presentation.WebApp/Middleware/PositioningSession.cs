using Microsoft.AspNetCore.Http;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Application.ViewModels.BattleshipGame;
using SocialLink.Core.Application.Helpers;

namespace SocialLink.Presentation.WebApp.Middleware
{
    public class PositioningSession : IPositioningSession
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public PositioningSession(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public PositioningShipViewModel? GetPositioningSession()
        {
            PositioningShipViewModel? voteViewModel = _httpContextAccessor.HttpContext?
                    .Session.Get<PositioningShipViewModel>("PositioningShip");

            if (voteViewModel == null)
            {
                return null;
            }

            return voteViewModel;
        }
    }
}
