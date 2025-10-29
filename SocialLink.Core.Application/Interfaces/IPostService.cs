using SocialLink.Core.Application.Commons.Result;
using SocialLink.Core.Application.Dto.Post;
using SocialLink.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.Interfaces
{
    public interface IPostService : IBaseService<PostDto, Post>
    {
        Task<Result<ICollection<PostDto>>> GetAllMyPostAsync(string id);

    }
}
