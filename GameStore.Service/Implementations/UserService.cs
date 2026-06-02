using GameStore.Core.Exceptions;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using GameStore.Service.Abstracts;

namespace GameStore.Service.Implementations;

public class UserService : IUserService
{
#region Fields

    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

#endregion
#region Constructor




    public UserService(
        IUserRepository userRepository,
        ITokenService tokenService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

#endregion
#region Public Methods




    public Task<User?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _userRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<(User User, string Token)> LoginAsync(string email, string username, string password, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
        if (user is null || !string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Invalid credentials");

        if (string.IsNullOrWhiteSpace(user.PasswordHash))
            throw new UnauthorizedAccessException("Account has no password set. Please reset your password.");

        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials");

        var token = _tokenService.GenerateToken(user);
        return (user, token);
    }

    public async Task<Guid> RegisterAsync(User user, string password, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.ExistsByEmailAsync(user.Email, null, cancellationToken))
            throw new ConflictException("Email already exists");

        if (await _userRepository.ExistsByUsernameAsync(user.Username, null, cancellationToken))
            throw new ConflictException("Username already exists");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        var userId = await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return userId;
    }

    public async Task<bool> UpdateUserAsync(User user, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.ExistsByEmailAsync(user.Email, user.Id, cancellationToken))
            throw new ConflictException("Email already exists");

        if (await _userRepository.ExistsByUsernameAsync(user.Username, user.Id, cancellationToken))
            throw new ConflictException("Username already exists");

        var updated = await _userRepository.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return updated;
    }

    public async Task ResetPasswordAsync(string email, string username, string newPassword, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
        if (user is null || !string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Invalid account details");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await _userRepository.UpdatePasswordAsync(user.Id, passwordHash, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }



#endregion
}
