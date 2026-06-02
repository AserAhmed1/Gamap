using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Games.Queries;

public class GetGameDetailsQuery : IRequest<ApiResponse<GameDetailDto>>
{
    #region Properties

    public Guid Id { get; set; }

    #endregion
}
