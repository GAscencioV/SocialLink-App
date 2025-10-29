using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.FriendshipRequest;
using SocialLink.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Interfaces
{
    public interface IFriendshipRequestService : IBaseService<FriendshipRequestDto, FriendshipRequest>
    {
        Task<Result<ICollection<FriendshipRequestDto>>> GetAllMyRelated(string id);

    }
}
