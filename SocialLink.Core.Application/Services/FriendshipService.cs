using AutoMapper;
using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.Friendship;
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
    public class FriendshipService : BaseService<FriendshipDto, Friendship>, IFriendshipService
    {
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly IMapper _mapper;

        public FriendshipService(IFriendshipRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _friendshipRepository = repository;
            _mapper = mapper;
        }

        public async Task<Result<ICollection<FriendshipDto>>> GetAllFriendsByUserId(string userId)
        {
            var entityList = await _friendshipRepository
                .GetAsync(f => f.UserAId == Guid.Parse(userId) || f.UserBId == Guid.Parse(userId));

            var dtoList = _mapper.Map<List<FriendshipDto>>(entityList.ToList());

            return Result<ICollection<FriendshipDto>>.Success(dtoList);
        }
    }
}
