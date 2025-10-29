using AutoMapper;
using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.Friendship;
using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Domain.Entities;
using SocialLink.Core.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Services
{
    public class UserService : BaseService<UserDto, User>, IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _userRepository = repository;
            _mapper = mapper;
        }

        public async Task<Result<ICollection<UserDto>>> GetAllFriendsByUserId(
            string userId,
            string? filter = null,
            ICollection<string>? allActiveUsersId = null,
            ICollection<string>? allCurrentOpponents = null
        )
        {
            List<Expression<Func<User, object>>>  includes = new()
                {
                    u => u.FriendshipsAsUserA,
                    u => u.FriendshipsAsUserB,
                };


            var entityList = await _userRepository.GetAsync(u => u.Id == Guid.Parse(userId), includes:includes);
            var friendsIds = entityList.SelectMany(u => u.Friendships.Select(u => u.UserAId == Guid.Parse(userId) ? u.UserBId : u.UserAId));

            var friendsList = await _userRepository
                .GetAsync(u => friendsIds.Contains(u.Id) && 
                (filter == null ? true : u.Username.Contains(filter)) &&
                (allActiveUsersId == null ? true : allActiveUsersId.Contains(u.Id.ToString())) &&
                (allCurrentOpponents == null ? true : !allCurrentOpponents.Contains(u.Id.ToString())) );

            var dtoList = _mapper.Map<List<UserDto>>(friendsList.ToList());

            return Result<ICollection<UserDto>>.Success(dtoList);
        }
    }
}
