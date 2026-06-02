using AutoMapper;
using GameStore.Data.Commons;
using GameStore.Data.Entities;

namespace GameStore.Infrastructure.Mapping;

public class OrderProfile : Profile
{
    public OrderProfile()

#region Mapping
{

        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.OrderedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalPrice))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dest => dest.GameTitle, opt => opt.MapFrom(src => src.Game.Title))
            .ForMember(dest => dest.PriceAtPurchase, opt => opt.MapFrom(src => src.Price));

#endregion
}
}
