using SocialLink.Core.Application.ViewModels.BattleshipGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Interfaces
{
    public interface IPositioningSession
    {
        PositioningShipViewModel? GetPositioningSession();
    }
}
