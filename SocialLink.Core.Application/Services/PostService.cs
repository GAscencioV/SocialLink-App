using AutoMapper;
using SocialLink.Core.Application.Commons.Result;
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
    public class PostService : BaseService<PostDto, Post>, IPostService
    {
        private readonly IPostRepository _postRepository;
        private readonly IMapper _mapper;

        public PostService(IPostRepository repository, IMapper mapper) : base(repository, mapper)
        {
            _postRepository = repository;
            _mapper = mapper;
        }

        public async Task<Result<ICollection<PostDto>>> GetAllMyPostAsync(string id)
        {
            var entityList = await _postRepository.GetAsync(
                u => u.UserId.ToString() == id, 
                q => q.OrderByDescending(u => u.CreatedAt),
                new List<Expression<Func<Post, object>>>
                {
                    p => p.User,
                    p => p.Comments,
                    p => p.Reactions
                });

            var dtoList = _mapper.Map<List<PostDto>>(entityList.ToList());

            return Result<ICollection<PostDto>>.Success(dtoList);
        }
    }
}
