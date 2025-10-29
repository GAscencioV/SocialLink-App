using AutoMapper;
using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.FriendshipRequest;
using SocialLink.Core.Application.Dto.Post;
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
    public class FriendshipRequestService : BaseService<FriendshipRequestDto, FriendshipRequest>, IFriendshipRequestService
    {
        private readonly IFriendshipRequestRepository _friendshipRequestRepository;
        private readonly IMapper _mapper;

        public FriendshipRequestService(IFriendshipRequestRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _friendshipRequestRepository = repository;
            _mapper = mapper;
        }

        public async Task<Result<ICollection<FriendshipRequestDto>>> GetAllMyRelated(string id)
        {
            var entityList = await _friendshipRequestRepository.GetAsync(
                u => u.ReceiverId == Guid.Parse(id) || u.SenderId == Guid.Parse(id),
                orderBy: null,
                new List<Expression<Func<FriendshipRequest, object>>>
                {
                    p => p.Receiver,
                    p => p.Sender,
                });

            var dtoList = _mapper.Map<List<FriendshipRequestDto>>(entityList.ToList());

            return Result<ICollection<FriendshipRequestDto>>.Success(dtoList);
        }
    }
}
