using AutoMapper;
using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.Attack;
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
    public class AttackService : BaseService<AttackDto, Attack>, IAttackService
    {
        private readonly IAttackRepository _attackRepository;
        private readonly IMapper _mapper;

        public AttackService(IAttackRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _attackRepository = repository;
            _mapper = mapper;
        }

        public async Task<Result<ICollection<AttackDto>>> GetAllMyByGameId(string userId, string gameId)
        {
            var entityList = await _attackRepository.GetAsync(a => a.AttackerId == Guid.Parse(userId) && a.GameId == Guid.Parse(gameId));

            var dtoList = _mapper.Map<List<AttackDto>>(entityList.ToList());

            return Result<ICollection<AttackDto>>.Success(dtoList);
        }
    }
}
