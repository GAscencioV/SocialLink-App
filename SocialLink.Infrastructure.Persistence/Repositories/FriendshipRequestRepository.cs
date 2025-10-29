using SocialLink.Core.Domain.Entities;
using SocialLink.Core.Domain.Interfaces;
using SocialLink.Infrastructure.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Infrastructure.Persistence.Repositories
{
    public class FriendshipRequestRepository : BaseRepository<FriendshipRequest>, IFriendshipRequestRepository
    {
        public FriendshipRequestRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
