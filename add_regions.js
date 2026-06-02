const fs = require('fs');
const path = require('path');
const root = __dirname;
let touched = 0;

function write(rel, content) {
  const full = path.join(root, rel);
  fs.mkdirSync(path.dirname(full), { recursive: true });
  fs.writeFileSync(full, content, 'utf8');
  touched++;
}

function wrapProps(classBody) {
  return `{\n    #region Properties\n${classBody.trim()}\n    #endregion\n}`;
}

// Commons DTOs - read and fix if needed
const commons = fs.readdirSync(path.join(root, 'GameStore.Data/Commons')).filter(f => f.endsWith('.cs'));
for (const file of commons) {
  const rel = `GameStore.Data/Commons/${file}`;
  let c = fs.readFileSync(path.join(root, rel), 'utf8');
  if (c.includes('#region') && !c.includes('#endregion')) {
    c = c.replace(/#region Properties\s*\n/g, '');
    c = c.replace(/(\{\s*\n)([\s\S]*?)(\n\})/, (_, open, body, close) => {
      const lines = body.trim().split('\n').map(l => '    ' + l.trim()).join('\n');
      return `${open}    #region Properties\n${lines}\n    #endregion${close}`;
    });
    write(rel, c);
  } else if (!c.includes('#region')) {
    c = c.replace(/(\{\s*\n)([\s\S]*?)(\n\})/, (_, open, body, close) => {
      const lines = body.trim().split('\n').map(l => '    ' + l.trim()).join('\n');
      return `${open}    #region Properties\n${lines}\n    #endregion${close}`;
    });
    write(rel, c);
  }
}

write('GameStore.Data/Context/AppDbContextFactory.cs', fs.readFileSync(path.join(root, 'GameStore.Data/Context/AppDbContextFactory.cs'), 'utf8')
  .replace(/#region[^\n]*\n/g, '')
  .replace(/#endregion\s*\n/g, '')
  .replace(/public class AppDbContextFactory[\s\S]*$/,
    `public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    #region Public Methods

    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer("Server=(localdb)\\\\mssqllocaldb;Database=GameStoreDb;Trusted_Connection=True;");
        return new AppDbContext(optionsBuilder.Options);
    }

    #endregion
}`));

// Infrastructure abstracts
const abstracts = fs.readdirSync(path.join(root, 'GameStore.Infrastructure/Abstracts')).filter(f => f.endsWith('.cs'));
for (const file of abstracts) {
  const rel = `GameStore.Infrastructure/Abstracts/${file}`;
  let c = fs.readFileSync(path.join(root, rel), 'utf8');
  if (c.includes('#region Members')) continue;
  c = c.replace(/(\{\s*\n)([\s\S]*?)(\n\})/, (_, open, body, close) => {
    const lines = body.trim().split('\n').map(l => '    ' + l.trim()).join('\n');
    return `${open}    #region Members\n${lines}\n    #endregion${close}`;
  });
  write(rel, c);
}

write('GameStore.Infrastructure/ModuleInfrastructureDependencies.cs', `using GameStore.Infrastructure.Abstracts;
using GameStore.Infrastructure.Context;
using GameStore.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GameStore.Infrastructure;

public static class ModuleInfrastructureDependencies
{
    #region Public Methods

    public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IGameRepository, GameRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ILibraryRepository, LibraryRepository>();
        services.AddScoped<IWishlistRepository, WishlistRepository>();

        return services;
    }

    #endregion
}
`);

write('GameStore.Service/ModuleServiceDependencies.cs', `using GameStore.Service.Abstracts;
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
`);

write('GameStore.Core/ModuleCoreDependencies.cs', `using Microsoft.Extensions.DependencyInjection;

namespace GameStore.Core;

public static class ModuleCoreDependencies
{
    #region Public Methods

    public static IServiceCollection AddCoreDependencies(this IServiceCollection services)
    {
        return services;
    }

    #endregion
}
`);

console.log(`add_regions touched ${touched} files`);
