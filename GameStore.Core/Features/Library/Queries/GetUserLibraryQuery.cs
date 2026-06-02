using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Library.Queries;

public class GetUserLibraryQuery : IRequest<ApiResponse<IReadOnlyList<LibraryItemDto>>>
{
    #region Properties

    public Guid UserId { get; set; }

    #endregion
}
