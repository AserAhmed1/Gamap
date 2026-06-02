using GameStore.Service.Abstracts;
using GameStore.Service.Implementations;
using Microsoft.Extensions.DependencyInjection;

namespace GameStore.Service;

public static class ModuleServiceDependencies
{
#region Public Methods

    public static IServiceCollection AddServiceDependencies(this IServiceCollection services)
    {
        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<ILibraryService, LibraryService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped<GetGamesHandler>();
        services.AddScoped<AddGameHandler>();
        services.AddScoped<UpdateGameHandler>();
        services.AddScoped<DeleteGameHandler>();
        services.AddScoped<BuyGameHandler>();
        services.AddScoped<CreateOrderHandler>();
        services.AddScoped<GetOrderHistoryHandler>();
        services.AddScoped<GetUserLibraryHandler>();
        services.AddScoped<GetGameDetailsHandler>();

        return services;
    }



#endregion
}
