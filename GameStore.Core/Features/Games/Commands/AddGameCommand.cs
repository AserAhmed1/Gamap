using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Games.Commands;

public class AddGameCommand : IRequest<ApiResponse<Guid>>
{
    #region Properties

    public CreateGameRequest Request { get; set; } = null!;

    #endregion
}
