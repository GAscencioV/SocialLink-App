using SocialLink.Core.Application.Dto.Coordinate;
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
    public interface ICoordinateService : IBaseService<CoordinateDto, Coordinate>
    {

    }
}
