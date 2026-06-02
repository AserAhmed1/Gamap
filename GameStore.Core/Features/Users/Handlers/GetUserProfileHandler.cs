using AutoMapper;
using GameStore.Core.Features.Users.Queries;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Users.Handlers;

public class GetUserProfileHandler : IRequestHandler<GetUserProfileQuery, ApiResponse<UserDto>>
{
#region Fields
    private readonly IUserService _userService;
    private readonly IMapper _mapper;

#endregion
#region Constructor

    public GetUserProfileHandler(IUserService userService, IMapper mapper)
    {
        _userService = userService;
        _mapper = mapper;
    }

#endregion
#region Handle

    public async Task<ApiResponse<UserDto>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await _userService.GetUserByIdAsync(request.UserId, cancellationToken);
        if (user is null) return ApiResponse<UserDto>.Fail("User not found");
        return ApiResponse<UserDto>.Success(_mapper.Map<UserDto>(user));
    }


#endregion
}
