using AutoMapper;
using SocialLink.Core.Application.Dto.Account;
using SocialLink.Core.Application.Dto.Attack;
using SocialLink.Core.Application.Dto.BattleshipGame;
using SocialLink.Core.Application.Dto.Comment;
using SocialLink.Core.Application.Dto.Coordinate;
using SocialLink.Core.Application.Dto.Friendship;
using SocialLink.Core.Application.Dto.FriendshipRequest;
using SocialLink.Core.Application.Dto.Post;
using SocialLink.Core.Application.Dto.Reaction;
using SocialLink.Core.Application.Dto.Ship;
using SocialLink.Core.Application.Dto.User;
using SocialLink.Core.Application.ViewModels.Account;
using SocialLink.Core.Application.ViewModels.Attack;
using SocialLink.Core.Application.ViewModels.BattleshipGame;
using SocialLink.Core.Application.ViewModels.Comment;
using SocialLink.Core.Application.ViewModels.Coordinate;
using SocialLink.Core.Application.ViewModels.Friendship;
using SocialLink.Core.Application.ViewModels.FriendshipRequest;
using SocialLink.Core.Application.ViewModels.Post;
using SocialLink.Core.Application.ViewModels.Reaction;
using SocialLink.Core.Application.ViewModels.Ship;
using SocialLink.Core.Application.ViewModels.User;
using SocialLink.Core.Domain.Entities;

namespace SocialLink.Core.Application.Mapping
{
    public class GeneralProfile : Profile
    {
        public GeneralProfile()
        {
            #region Account
            CreateMap<CreateUserViewModel, ApplicationUserDto>()
                .ReverseMap();

            CreateMap<LoginViewModel, LoginDto>()
                .ReverseMap();

            CreateMap<ForgotPasswordViewModel, ForgotPasswordDto>()
                .ReverseMap();

            CreateMap<ResetPasswordViewModel, ResetPasswordDto>()
                .ReverseMap();

            #endregion

            #region User

            CreateMap<User, UserDto>()
                .ReverseMap();

            CreateMap<CreateUserViewModel, UserDto>()
                .ReverseMap();

            CreateMap<UserViewModel, UserDto>()
                .ReverseMap();



            #endregion

            #region Post    

            CreateMap<Post, PostDto>()
                .ReverseMap();

            CreateMap<CreatePostViewModel, PostDto>()
                .ReverseMap();

            CreateMap<EditPostViewModel, PostDto>()
                .ForMember(src => src.CreatedAt, act => act.Ignore())
                .ReverseMap();

            CreateMap<PostViewModel, PostDto>()
                .ReverseMap();

            #endregion

            #region Comment

            CreateMap<Comment, CommentDto>()
                .ReverseMap();

            CreateMap<SaveCommentViewModel, CommentDto>()
                .ReverseMap();

            CreateMap<CommentViewModel, CommentDto>()
                .ReverseMap();

            #endregion

            #region Comment

            CreateMap<Reaction, ReactionDto>()
                .ReverseMap();

            CreateMap<ReactionViewModel, ReactionDto>()
                .ReverseMap();

            CreateMap<SetReactionViewModel, ReactionDto>()
                .ReverseMap();

            #endregion

            #region FriendshipRequest

            CreateMap<FriendshipRequest, FriendshipRequestDto>()
                .ReverseMap();

            CreateMap<FriendshipRequestViewModel, FriendshipRequestDto>()
                .ReverseMap();

            CreateMap<ResponseFriendshipRequestViewModel, FriendshipRequestDto>()
                .ReverseMap();
    
            #endregion

            #region Friendship

            CreateMap<Friendship, FriendshipDto>()
                .ReverseMap();

            CreateMap<FriendshipViewModel, FriendshipDto>()
                .ReverseMap();


            #endregion

            #region BattleshipGame

            CreateMap<BattleshipGame, BattleshipGameDto>()
                .ReverseMap();

            CreateMap<BattleshipGameViewModel, BattleshipGameDto>()
               .ReverseMap();


            #endregion

            #region Ship

            CreateMap<Ship, ShipDto>()
                .ReverseMap();

            CreateMap<ShipViewModel, ShipDto>()
                .ReverseMap();

            CreateMap<SetShipViewModel, ShipDto>()
                .ReverseMap();


            #endregion

            #region Coordinate

            CreateMap<Coordinate, CoordinateDto>()
                .ReverseMap();

            CreateMap<CoordinateViewModel, CoordinateDto>()
                .ReverseMap();


            #endregion

            #region Attack

            CreateMap<Attack, AttackDto>()
                .ReverseMap();

            CreateMap<AttackViewModel, AttackDto>()
                .ReverseMap();


            #endregion

        }
    }
}
