using GameStore.Core.Wrappers;
using MediatR;

namespace GameStore.Core.Features.Users.Commands;

public class ResetPasswordCommand : IRequest<ApiResponse<string>>
{
#region Properties
    public string Email { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string NewPassword { get; set; } = null!;






#endregion
}
