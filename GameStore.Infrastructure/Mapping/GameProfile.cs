using AutoMapper;
using GameStore.Core.Features.Games.Commands;
using GameStore.Data.Commons;
using GameStore.Data.Entities;

namespace GameStore.Infrastructure.Mapping;

public class GameProfile : Profile
{
    public GameProfile()

#region Mapping
{

        CreateMap<CreateGameRequest, Game>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(dest => dest.ReleaseDate, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(_ => string.Empty))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true));

        CreateMap<AddGameCommand, Game>()
            .IncludeMembers(src => src.Request);

        CreateMap<UpdateGameRequest, Game>()
            .ForAllMembers(opt => opt.Condition((_, _, srcMember) =>
                srcMember switch
                {
                    null => false,
                    string value => !string.IsNullOrWhiteSpace(value),
                    _ => true
                }));

        CreateMap<UpdateGameCommand, Game>();

        CreateMap<Game, GameDto>()
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category.Name));

        CreateMap<Game, GameDetailDto>()
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category.Name));

#endregion
}
}
