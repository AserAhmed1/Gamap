using AutoMapper;
using GameStore.Core.Features.Library.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Library.Handlers;

public class GetUserLibraryHandler : IRequestHandler<GetUserLibraryQuery, ApiResponse<IReadOnlyList<LibraryItemDto>>>
{
#region Fields
    private readonly ILibraryService _libraryService;
    private readonly IMapper _mapper;

#endregion
#region Constructor

    public GetUserLibraryHandler(ILibraryService libraryService, IMapper mapper)
    {
        _libraryService = libraryService;
        _mapper = mapper;
    }

#endregion
#region Handle

    public async Task<ApiResponse<IReadOnlyList<LibraryItemDto>>> Handle(GetUserLibraryQuery request, CancellationToken cancellationToken)
    {
        var items = await _libraryService.GetUserLibraryAsync(request.UserId, cancellationToken);
        return ApiResponse<IReadOnlyList<LibraryItemDto>>.Success(_mapper.Map<IReadOnlyList<LibraryItemDto>>(items));
    }


#endregion
}
