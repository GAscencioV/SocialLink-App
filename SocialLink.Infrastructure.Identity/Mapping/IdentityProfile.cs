using AutoMapper;
using SocialLink.Core.Application.Dto.Account;
using SocialLink.Infrastructure.Identity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Infrastructure.Identity.Mapping
{
    public class IdentityProfile : Profile
    {
        public IdentityProfile()
        {
            CreateMap<ApplicationUserDto, ApplicationUser>()
                .ForMember(au => au.Id, act => act.Ignore())
                .ReverseMap();
        }
    }
}
