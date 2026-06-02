using GameStore.Core.Wrappers;
using MediatR;

namespace GameStore.Core.Features.Games.Commands;

public class DeleteGameCommand : IRequest<ApiResponse<bool>>
{
    #region Properties

    public Guid Id { get; set; }

    #endregion
}
