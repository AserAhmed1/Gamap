using GameStore.Core.Wrappers;
using MediatR;

namespace GameStore.Core.Features.Wishlist.Commands;

public class RemoveWishlistItemCommand : IRequest<ApiResponse<bool>>
{
    #region Properties

    public Guid UserId { get; set; }
    public Guid GameId { get; set; }

    #endregion
}
