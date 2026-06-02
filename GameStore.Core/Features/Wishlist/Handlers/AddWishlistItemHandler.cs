using GameStore.Core.Features.Wishlist.Commands;
using GameStore.Core.Wrappers;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Wishlist.Handlers;

public class AddWishlistItemHandler : IRequestHandler<AddWishlistItemCommand, ApiResponse<bool>>
{
#region Fields
    private readonly IWishlistService _wishlistService;

#endregion
#region Constructor

    public AddWishlistItemHandler(IWishlistService wishlistService) => _wishlistService = wishlistService;

#endregion
#region Handle

    public async Task<ApiResponse<bool>> Handle(AddWishlistItemCommand request, CancellationToken cancellationToken)
    {
        var result = await _wishlistService.AddToWishlistAsync(request.UserId, request.GameId, cancellationToken);
        return result ? ApiResponse<bool>.Success(true, "Added to wishlist") : ApiResponse<bool>.Fail("Could not add to wishlist");
    }


#endregion
}
