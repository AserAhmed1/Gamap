using AutoMapper;
using GameStore.Core.Features.Users.Commands;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Users.Handlers;

public class UpdateUserProfileHandler : IRequestHandler<UpdateUserProfileCommand, ApiResponse<UserDto>>
{
#region Fields
    private readonly IUserService _userService;
    private readonly IMapper _mapper;

#endregion
#region Constructor

    public UpdateUserProfileHandler(IUserService userService, IMapper mapper)
    {
        _userService = userService;
        _mapper = mapper;
    }

#endregion
#region Handle

    public async Task<ApiResponse<UserDto>> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var user = await _userService.GetUserByIdAsync(request.UserId, cancellationToken);
        if (user is null) return ApiResponse<UserDto>.Fail("User not found");
        _mapper.Map(request.Request, user);
        await _userService.UpdateUserAsync(user, cancellationToken);
        return ApiResponse<UserDto>.Success(_mapper.Map<UserDto>(user), "Profile updated successfully");
    }


#endregion
}
