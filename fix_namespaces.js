const fs = require('fs');
const path = require('path');
const root = __dirname;
let touched = 0;
function write(rel, c) { fs.writeFileSync(path.join(root, rel), c, 'utf8'); touched++; }

function ns(rel) {
  return rel.replace(/^GameStore\.Core\//, 'GameStore.Core.').replace(/\/[^/]+\.cs$/, '');
}

function cmd(rel, name, usings, reqType, props) {
  write(rel, `${usings.join('\n')}\n\nnamespace ${ns(rel)};\n\npublic class ${name} : IRequest<${reqType}>\n{\n    #region Properties\n\n${props.map(p=>'    public '+p).join('\n')}\n\n    #endregion\n}\n`);
}

cmd('GameStore.Core/Features/Orders/Commands/BuyGameCommand.cs', 'BuyGameCommand',
  ['using GameStore.Core.Wrappers;', 'using GameStore.Data.Commons;', 'using MediatR;'],
  'ApiResponse<OrderDto>', ['Guid UserId { get; set; }', 'List<Guid> GameIds { get; set; } = [];']);

cmd('GameStore.Core/Features/Orders/Queries/GetOrderHistoryQuery.cs', 'GetOrderHistoryQuery',
  ['using GameStore.Core.Wrappers;', 'using GameStore.Data.Commons;', 'using MediatR;'],
  'ApiResponse<IReadOnlyList<OrderDto>>', ['Guid UserId { get; set; }']);

cmd('GameStore.Core/Features/Library/Queries/GetUserLibraryQuery.cs', 'GetUserLibraryQuery',
  ['using GameStore.Core.Wrappers;', 'using GameStore.Data.Commons;', 'using MediatR;'],
  'ApiResponse<IReadOnlyList<LibraryItemDto>>', ['Guid UserId { get; set; }']);

cmd('GameStore.Core/Features/Games/Queries/GetGameDetailsQuery.cs', 'GetGameDetailsQuery',
  ['using GameStore.Core.Wrappers;', 'using GameStore.Data.Commons;', 'using MediatR;'],
  'ApiResponse<GameDetailDto>', ['Guid Id { get; set; }']);

cmd('GameStore.Core/Features/Wishlist/Queries/GetUserWishlistQuery.cs', 'GetUserWishlistQuery',
  ['using GameStore.Core.Wrappers;', 'using GameStore.Data.Commons;', 'using MediatR;'],
  'ApiResponse<IReadOnlyList<GameDto>>', ['Guid UserId { get; set; }']);

cmd('GameStore.Core/Features/Wishlist/Commands/AddWishlistItemCommand.cs', 'AddWishlistItemCommand',
  ['using GameStore.Core.Wrappers;', 'using MediatR;'],
  'ApiResponse<bool>', ['Guid UserId { get; set; }', 'Guid GameId { get; set; }']);

cmd('GameStore.Core/Features/Wishlist/Commands/RemoveWishlistItemCommand.cs', 'RemoveWishlistItemCommand',
  ['using GameStore.Core.Wrappers;', 'using MediatR;'],
  'ApiResponse<bool>', ['Guid UserId { get; set; }', 'Guid GameId { get; set; }']);

write('GameStore.Core/Features/Orders/Validators/BuyGameValidator.cs', `using FluentValidation;
using GameStore.Core.Features.Orders.Commands;

namespace GameStore.Core.Features.Orders.Validators;

public class BuyGameValidator : AbstractValidator<BuyGameCommand>
{
    #region Constructor

    public BuyGameValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.GameIds).NotEmpty();
    }

    #endregion
}
`);

console.log(`fix namespaces: ${touched}`);
