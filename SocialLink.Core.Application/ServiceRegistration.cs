using Microsoft.Extensions.DependencyInjection;
using SocialLink.Core.Application.Interfaces;
using SocialLink.Core.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Core.Application
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            services.AddScoped(typeof(IBaseService<,>), typeof(BaseService<,>));
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IPostService, PostService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IReactionService, ReactionService>();
            services.AddScoped<IFriendshipService, FriendshipService>();
            services.AddScoped<IFriendshipRequestService, FriendshipRequestService>();
            services.AddScoped<IBattleshipGameService, BattleshipGameService>();
            services.AddScoped<IShipService, ShipService>();
            services.AddScoped<ICoordinateService, CoordinateService>();
            services.AddScoped<IAttackService, AttackService>();

            return services;
        }
    }
}
