using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.Friendship;
using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Interfaces
{
    public interface IUserService : IBaseService<UserDto, User>
    {
        Task<Result<ICollection<UserDto>>> GetAllFriendsByUserId(string userId, string? filter = null, ICollection<string>? allActiveUsersId = null, ICollection<string>? allCurrentOpponents = null);

    }
}
