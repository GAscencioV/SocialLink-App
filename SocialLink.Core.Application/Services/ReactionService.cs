using AutoMapper;
using SocialLink.Core.Application.Dto.Reaction;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Domain.Entities;
using SocialLink.Core.Domain.Interfaces;

namespace SocialLink.Core.Application.Services
{
    public class ReactionService : BaseService<ReactionDto, Reaction>, IReactionService
    {
        public ReactionService(IReactionRepository repository, IMapper mapper) : base(repository, mapper)
        {
        }
    }
}
