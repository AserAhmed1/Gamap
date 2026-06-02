using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Wishlist.Queries;

public class GetUserWishlistQuery : IRequest<ApiResponse<IReadOnlyList<GameDto>>>
{
    #region Properties

    public Guid UserId { get; set; }

    #endregion
}
