const fs = require('fs');
const path = require('path');
const root = __dirname;
let touched = 0;
function write(rel, c) { fs.writeFileSync(path.join(root, rel), c, 'utf8'); touched++; }
function del(rel) { if (fs.existsSync(path.join(root, rel))) { fs.unlinkSync(path.join(root, rel)); touched++; } }

// Remove duplicate DTOs - use GameStore.Data.Commons
['GameStore.Core/Wrappers/OrderDto.cs', 'GameStore.Core/Wrappers/GameDetailDto.cs', 'GameStore.Core/Wrappers/LibraryGameDto.cs'].forEach(del);

function cmd(rel, name, props, reqType) {
  write(rel, `using GameStore.Core.Wrappers;\nusing MediatR;\n\nnamespace ${rel.replace(/^GameStore\.Core\//,'GameStore.Core.').replace(/\//g,'.').replace(/\.cs$/,'')};\n\npublic class ${name} : IRequest<${reqType}>\n{\n    #region Properties\n\n${props.map(p=>'    public '+p).join('\n')}\n\n    #endregion\n}\n`);
}

cmd('GameStore.Core/Features/Orders/Commands/BuyGameCommand.cs', 'BuyGameCommand', ['Guid UserId { get; set; }', 'List<Guid> GameIds { get; set; } = [];'], 'ApiResponse<OrderDto>');
cmd('GameStore.Core/Features/Orders/Commands/CreateOrderCommand.cs', 'CreateOrderCommand', ['Guid UserId { get; set; }', 'List<Guid> GameIds { get; set; } = [];'], 'ApiResponse<Guid>');
cmd('GameStore.Core/Features/Orders/Queries/GetOrderHistoryQuery.cs', 'GetOrderHistoryQuery', ['Guid UserId { get; set; }'], 'ApiResponse<IReadOnlyList<OrderDto>>');
cmd('GameStore.Core/Features/Library/Queries/GetUserLibraryQuery.cs', 'GetUserLibraryQuery', ['Guid UserId { get; set; }'], 'ApiResponse<IReadOnlyList<LibraryItemDto>>');
cmd('GameStore.Core/Features/Games/Queries/GetGameDetailsQuery.cs', 'GetGameDetailsQuery', ['Guid Id { get; set; }'], 'ApiResponse<GameDetailDto>');
cmd('GameStore.Core/Features/Wishlist/Queries/GetUserWishlistQuery.cs', 'GetUserWishlistQuery', ['Guid UserId { get; set; }'], 'ApiResponse<IReadOnlyList<GameDto>>');
cmd('GameStore.Core/Features/Wishlist/Commands/AddWishlistItemCommand.cs', 'AddWishlistItemCommand', ['Guid UserId { get; set; }', 'Guid GameId { get; set; }'], 'ApiResponse<bool>');
cmd('GameStore.Core/Features/Wishlist/Commands/RemoveWishlistItemCommand.cs', 'RemoveWishlistItemCommand', ['Guid UserId { get; set; }', 'Guid GameId { get; set; }'], 'ApiResponse<bool>');

write('GameStore.Core/Features/Games/Commands/AddGameCommand.cs', `using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Games.Commands;

public class AddGameCommand : IRequest<ApiResponse<Guid>>
{
    #region Properties

    public CreateGameRequest Request { get; set; } = null!;

    #endregion
}
`);

write('GameStore.Core/Features/Games/Commands/DeleteGameCommand.cs', `using GameStore.Core.Wrappers;
using MediatR;

namespace GameStore.Core.Features.Games.Commands;

public class DeleteGameCommand : IRequest<ApiResponse<bool>>
{
    #region Properties

    public Guid Id { get; set; }

    #endregion
}
`);

write('GameStore.Core/Features/Games/Commands/UpdateGameCommand.cs', `using GameStore.Core.Wrappers;
using MediatR;

namespace GameStore.Core.Features.Games.Commands;

public class UpdateGameCommand : IRequest<ApiResponse<bool>>
{
    #region Properties

    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int CategoryId { get; set; }

    #endregion
}
`);

write('GameStore.Core/Features/Games/Queries/GetGamesQuery.cs', `using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Games.Queries;

public class GetGamesQuery : PaginationRequest, IRequest<ApiResponse<PaginatedResult<GameDto>>>
{
    #region Properties

    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    #endregion
}
`);

// Fix handlers to use Data.Commons DTOs explicitly where needed
const handlerFix = (rel, content) => write(rel, content);

handlerFix('GameStore.Core/Features/Orders/Handlers/BuyGameHandler.cs', fs.readFileSync(path.join(root,'GameStore.Core/Features/Orders/Handlers/BuyGameHandler.cs'),'utf8').replace('using GameStore.Data.Commons;', 'using OrderDto = GameStore.Data.Commons.OrderDto;\nusing GameStore.Data.Commons;'));
handlerFix('GameStore.Core/Features/Orders/Handlers/GetOrderHistoryHandler.cs', fs.readFileSync(path.join(root,'GameStore.Core/Features/Orders/Handlers/GetOrderHistoryHandler.cs'),'utf8').replace('using GameStore.Data.Commons;', 'using OrderDto = GameStore.Data.Commons.OrderDto;\nusing GameStore.Data.Commons;'));
handlerFix('GameStore.Core/Features/Games/Handlers/GetGamesDetailsHandler.cs', fs.readFileSync(path.join(root,'GameStore.Core/Features/Games/Handlers/GetGamesDetailsHandler.cs'),'utf8').replace('using GameStore.Data.Commons;', 'using GameDetailDto = GameStore.Data.Commons.GameDetailDto;\nusing GameStore.Data.Commons;'));

// Add missing usings to command files
['BuyGameCommand','CreateOrderCommand','GetOrderHistoryQuery','GetUserLibraryQuery','GetGameDetailsQuery','GetUserWishlistQuery'].forEach(name => {});

const orderCmd = fs.readFileSync(path.join(root,'GameStore.Core/Features/Orders/Commands/BuyGameCommand.cs'),'utf8');
write('GameStore.Core/Features/Orders/Commands/BuyGameCommand.cs', orderCmd.replace('using GameStore.Core.Wrappers;', 'using GameStore.Core.Wrappers;\nusing GameStore.Data.Commons;'));
write('GameStore.Core/Features/Orders/Commands/CreateOrderCommand.cs', fs.readFileSync(path.join(root,'GameStore.Core/Features/Orders/Commands/CreateOrderCommand.cs'),'utf8').replace(/^using[\s\S]*?;\n\nnamespace/, 'using GameStore.Core.Wrappers;\nusing MediatR;\n\nnamespace').replace('public class CreateOrderCommand', 'public class CreateOrderCommand : IRequest<ApiResponse<Guid>>'));
write('GameStore.Core/Features/Orders/Queries/GetOrderHistoryQuery.cs', fs.readFileSync(path.join(root,'GameStore.Core/Features/Orders/Queries/GetOrderHistoryQuery.cs'),'utf8').replace('using GameStore.Core.Wrappers;', 'using GameStore.Core.Wrappers;\nusing GameStore.Data.Commons;'));
write('GameStore.Core/Features/Library/Queries/GetUserLibraryQuery.cs', fs.readFileSync(path.join(root,'GameStore.Core/Features/Library/Queries/GetUserLibraryQuery.cs'),'utf8').replace('using GameStore.Core.Wrappers;', 'using GameStore.Core.Wrappers;\nusing GameStore.Data.Commons;'));
write('GameStore.Core/Features/Games/Queries/GetGameDetailsQuery.cs', fs.readFileSync(path.join(root,'GameStore.Core/Features/Games/Queries/GetGameDetailsQuery.cs'),'utf8').replace('using GameStore.Core.Wrappers;', 'using GameStore.Core.Wrappers;\nusing GameStore.Data.Commons;'));
write('GameStore.Core/Features/Wishlist/Queries/GetUserWishlistQuery.cs', fs.readFileSync(path.join(root,'GameStore.Core/Features/Wishlist/Queries/GetUserWishlistQuery.cs'),'utf8').replace('using GameStore.Core.Wrappers;', 'using GameStore.Core.Wrappers;\nusing GameStore.Data.Commons;'));

console.log(`fix_solution4 touched ${touched}`);
