using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Users.Commands;

public class RegisterUserCommand : RegisterUserRequest, IRequest<ApiResponse<Guid>>
{
}
