using AutoMapper;
using SocialLink.Core.Application.Dto.Coordinate;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Domain.Entities;
using SocialLink.Core.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Services
{
    public class CoordinateService : BaseService<CoordinateDto, Coordinate>, ICoordinateService
    {
        public CoordinateService(ICoordinateRepository repository, IMapper mapper) : base(repository, mapper)
        {
        }
    }
}
