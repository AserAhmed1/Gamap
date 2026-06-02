using GameStore.Core.Features.Wishlist.Commands;
using GameStore.Core.Wrappers;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Wishlist.Handlers;

public class RemoveWishlistItemHandler : IRequestHandler<RemoveWishlistItemCommand, ApiResponse<bool>>
{
#region Fields
    private readonly IWishlistService _wishlistService;

#endregion
#region Constructor

    public RemoveWishlistItemHandler(IWishlistService wishlistService) => _wishlistService = wishlistService;

#endregion
#region Handle

    public async Task<ApiResponse<bool>> Handle(RemoveWishlistItemCommand request, CancellationToken cancellationToken)
    {
        var result = await _wishlistService.RemoveFromWishlistAsync(request.UserId, request.GameId, cancellationToken);
        return result ? ApiResponse<bool>.Success(true, "Removed from wishlist") : ApiResponse<bool>.Fail("Could not remove from wishlist");
    }


#endregion
}
