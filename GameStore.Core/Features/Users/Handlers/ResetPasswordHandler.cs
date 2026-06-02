using GameStore.Core.Features.Users.Commands;
using GameStore.Core.Wrappers;
using GameStore.Service.Abstracts;
using MediatR;

namespace GameStore.Core.Features.Users.Handlers;

public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, ApiResponse<string>>
{
#region Fields
    private readonly IUserService _userService;

#endregion
#region Constructor

    public ResetPasswordHandler(IUserService userService) => _userService = userService;

#endregion
#region Handle

    public async Task<ApiResponse<string>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        await _userService.ResetPasswordAsync(request.Email, request.Username, request.NewPassword, cancellationToken);
        return ApiResponse<string>.Success("Password reset successfully.", "Password reset successfully.");
    }


#endregion
}
