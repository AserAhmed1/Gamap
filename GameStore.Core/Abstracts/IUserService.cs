using GameStore.Data.Entities;

namespace GameStore.Service.Abstracts;

public interface IUserService
{
    #region Members

    Task<User?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(User User, string Token)> LoginAsync(string email, string username, string password, CancellationToken cancellationToken = default);
    Task<Guid> RegisterAsync(User user, string password, CancellationToken cancellationToken = default);
    Task<bool> UpdateUserAsync(User user, CancellationToken cancellationToken = default);
    Task ResetPasswordAsync(string email, string username, string newPassword, CancellationToken cancellationToken = default);
    #endregion
}
