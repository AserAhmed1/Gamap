using AutoMapper;
using GameStore.Core.Features.Wishlist.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Wishlist.Handlers;

public class GetUserWishlistHandler : IRequestHandler<GetUserWishlistQuery, ApiResponse<IReadOnlyList<GameDto>>>
{
#region Fields
    private readonly IWishlistService _wishlistService;
    private readonly IMapper _mapper;

#endregion
#region Constructor

    public GetUserWishlistHandler(IWishlistService wishlistService, IMapper mapper)
    {
        _wishlistService = wishlistService;
        _mapper = mapper;
    }

#endregion
#region Handle

    public async Task<ApiResponse<IReadOnlyList<GameDto>>> Handle(GetUserWishlistQuery request, CancellationToken cancellationToken)
    {
        var items = await _wishlistService.GetUserWishlistAsync(request.UserId, cancellationToken);
        var games = items.Select(i => i.Game).ToList();
        return ApiResponse<IReadOnlyList<GameDto>>.Success(_mapper.Map<IReadOnlyList<GameDto>>(games));
    }


#endregion
}
