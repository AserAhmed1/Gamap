using AutoMapper;
using GameStore.Data.Commons;
using GameStore.Data.Entities;

namespace GameStore.Infrastructure.Mapping;

public class LibraryProfile : Profile
{
    public LibraryProfile()

#region Mapping
{

        CreateMap<LibraryItem, LibraryItemDto>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Game.Title))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Game.Description))
            .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(src => src.Game.CoverImageUrl))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Game.Category.Name))
            .ForMember(dest => dest.Platform, opt => opt.MapFrom(src => src.Game.Platform))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Game.Price))
            .ForMember(dest => dest.MinRam, opt => opt.MapFrom(src => src.Game.MinRam))
            .ForMember(dest => dest.MinGpu, opt => opt.MapFrom(src => src.Game.MinGpu))
            .ForMember(dest => dest.MinCpu, opt => opt.MapFrom(src => src.Game.MinCpu))
            .ForMember(dest => dest.MinOs, opt => opt.MapFrom(src => src.Game.MinOs))
            .ForMember(dest => dest.MinStorage, opt => opt.MapFrom(src => src.Game.MinStorage))
            .ForMember(dest => dest.PlayUrl, opt => opt.MapFrom(src => BuildStoreUrl(src.Game.Title)))
            .ForMember(dest => dest.DownloadUrl, opt => opt.MapFrom(_ => (string?)null));

        CreateMap<LibraryItem, LibraryGameDto>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Game.Title))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Game.Description))
            .ForMember(dest => dest.CoverImageUrl, opt => opt.MapFrom(src => src.Game.CoverImageUrl))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Game.Category.Name))
            .ForMember(dest => dest.Platform, opt => opt.MapFrom(src => src.Game.Platform))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Game.Price))
            .ForMember(dest => dest.MinRam, opt => opt.MapFrom(src => src.Game.MinRam))
            .ForMember(dest => dest.MinGpu, opt => opt.MapFrom(src => src.Game.MinGpu))
            .ForMember(dest => dest.MinCpu, opt => opt.MapFrom(src => src.Game.MinCpu))
            .ForMember(dest => dest.MinOs, opt => opt.MapFrom(src => src.Game.MinOs))
            .ForMember(dest => dest.MinStorage, opt => opt.MapFrom(src => src.Game.MinStorage))
            .ForMember(dest => dest.PlayUrl, opt => opt.MapFrom(src => BuildStoreUrl(src.Game.Title)))
            .ForMember(dest => dest.DownloadUrl, opt => opt.MapFrom(_ => (string?)null));

#endregion
}

    private static string BuildStoreUrl(string title) =>
        $"/store/{Uri.EscapeDataString(title.ToLowerInvariant().Replace(' ', '-'))}";
}
