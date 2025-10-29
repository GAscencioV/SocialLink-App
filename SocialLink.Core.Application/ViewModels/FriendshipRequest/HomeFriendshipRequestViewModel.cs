using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application.ViewModels.FriendshipRequest
{
    public class HomeFriendshipRequestViewModel
    {
        public ICollection<FriendshipRequestViewModel> Received { get; set; } = new List<FriendshipRequestViewModel>();
        public ICollection<FriendshipRequestViewModel> Sent { get; set; } = new List<FriendshipRequestViewModel>();
    }
}
