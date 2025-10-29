using Microsoft.EntityFrameworkCore;
using SocialLink.Core.Domain.Entities;
using SocialLink.Core.Domain.Interfaces;
using SocialLink.Infrastructure.Persistence.Contexts;

namespace SocialLink.Infrastructure.Persistence.Repositories
{
    public class PostRepository : BaseRepository<Post>, IPostRepository
    {

        public PostRepository(ApplicationDbContext context) : base(context)
        {
        }

    }
}
