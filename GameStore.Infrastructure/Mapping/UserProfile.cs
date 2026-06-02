using AutoMapper;
using GameStore.Core.Features.Users.Commands;
using GameStore.Data.Commons;
using GameStore.Data.Entities;

namespace GameStore.Infrastructure.Mapping;

public class UserProfile : Profile
{
    public UserProfile()

#region Mapping
{

        CreateMap<RegisterUserRequest, User>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username.Trim()))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Trim()))
            .ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.DisplayName.Trim()));

        CreateMap<RegisterUserCommand, User>()
            .IncludeMembers(src => src);

        CreateMap<UpdateUserRequest, User>()
            .ForMember(dest => dest.Username, opt =>
            {
                opt.PreCondition(src => !string.IsNullOrWhiteSpace(src.Username));
                opt.MapFrom(src => src.Username!.Trim());
            })
            .ForMember(dest => dest.Email, opt =>
            {
                opt.PreCondition(src => !string.IsNullOrWhiteSpace(src.Email));
                opt.MapFrom(src => src.Email!.Trim());
            })
            .ForMember(dest => dest.DisplayName, opt =>
            {
                opt.PreCondition(src => !string.IsNullOrWhiteSpace(src.DisplayName));
                opt.MapFrom(src => src.DisplayName!.Trim());
            });

        CreateMap<User, UserDto>();
        CreateMap<User, UserProfileDto>();

#endregion
}
}
