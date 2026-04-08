using GameStore.Service.Implementations;
using Microsoft.Extensions.DependencyInjection;

namespace GameStore.Service
{
    public static class ModuleServiceDependencies
    {
        public static IServiceCollection AddServiceDependencies(this IServiceCollection services)
        {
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
    }
}