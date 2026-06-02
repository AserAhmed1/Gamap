using GameStore.Core.Features.Users.Commands;
using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Users.Commands;

public class LoginUserCommand : IRequest<ApiResponse<UserDto>>
{
    #region Properties

    public string Email { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;

    #endregion
}
