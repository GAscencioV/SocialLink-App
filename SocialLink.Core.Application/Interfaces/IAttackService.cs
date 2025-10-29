using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.Attack;
using SocialLink.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Interfaces
{
    public interface IAttackService : IBaseService<AttackDto, Attack>
    {
        Task<Result<ICollection<AttackDto>>> GetAllMyByGameId(string userId, string gameId);
    }
}
