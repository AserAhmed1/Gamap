using GameStore.Core.Wrappers;
using GameStore.Data.Commons;
using MediatR;

namespace GameStore.Core.Features.Users.Queries;

public class GetUserProfileQuery : IRequest<ApiResponse<UserDto>>
{
    #region Properties

    public Guid UserId { get; set; }

    #endregion

    #region Constructor

    public GetUserProfileQuery(Guid userId)
    {
        UserId = userId;
    }

    #endregion
}
