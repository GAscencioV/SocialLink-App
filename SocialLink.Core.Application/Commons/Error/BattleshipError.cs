using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Commons.Error
{
    public class BattleshipError
    {
        public static BaseError InvalidPlacement => new BaseError("InvalidPlacement", $"The selected direction and starting cell would place part of the ship outside the board. Please choose a different direction or starting cell.");
        public static BaseError OverlapDetected => new BaseError("OverlapDetected", $"The current placement would position the ship on top of another one. Please change the direction or starting cell.");

    }
}
