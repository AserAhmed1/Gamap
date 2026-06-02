using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Users.Commands;

public class UpdateUserProfileCommand : IRequest<ApiResponse<UserDto>>
{
#region Properties
    public Guid UserId { get; set; }
    public UpdateUserRequest Request { get; set; } = null!;





#endregion
}
