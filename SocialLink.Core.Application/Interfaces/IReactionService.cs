using SocialLink.Core.Application.Dto.Reaction;
using SocialLink.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Interfaces
{
    public interface IReactionService : IBaseService<ReactionDto, Reaction>
    {
    }
}
