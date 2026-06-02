using AutoMapper;
using GameStore.Core.Features.Users.Commands;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Users.Handlers;

public class LoginUserHandler : IRequestHandler<LoginUserCommand, ApiResponse<UserDto>>
{
#region Fields
    private readonly IUserService _userService;
    private readonly IMapper _mapper;

#endregion
#region Constructor

    public LoginUserHandler(IUserService userService, IMapper mapper)
    {
        _userService = userService;
        _mapper = mapper;
    }

#endregion
#region Handle

    public async Task<ApiResponse<UserDto>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var result = await _userService.LoginAsync(request.Email, request.Username, request.Password, cancellationToken);
        var dto = _mapper.Map<UserDto>(result.User);
        dto.Token = result.Token;
        return ApiResponse<UserDto>.Success(dto, "Login successful");
    }


#endregion
}
