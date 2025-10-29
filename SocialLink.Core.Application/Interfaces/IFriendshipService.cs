using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.Friendship;
using SocialLink.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Interfaces
{
    public interface IFriendshipService : IBaseService<FriendshipDto, Friendship>
    {
        Task<Result<ICollection<FriendshipDto>>> GetAllFriendsByUserId(string userId);
    }
}
