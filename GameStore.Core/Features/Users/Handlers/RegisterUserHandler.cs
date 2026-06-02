using AutoMapper;
using GameStore.Core.Features.Users.Commands;
using GameStore.Core.Wrappers;
using GameStore.Data.Entities;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Users.Handlers;

public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, ApiResponse<Guid>>
{
#region Fields
    private readonly IUserService _userService;
    private readonly IMapper _mapper;

#endregion
#region Constructor

    public RegisterUserHandler(IUserService userService, IMapper mapper)
    {
        _userService = userService;
        _mapper = mapper;
    }

#endregion
#region Handle

    public async Task<ApiResponse<Guid>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var user = _mapper.Map<User>(request);
        var id = await _userService.RegisterAsync(user, request.Password, cancellationToken);
        return ApiResponse<Guid>.Success(id, "User registered successfully");
    }


#endregion
}
