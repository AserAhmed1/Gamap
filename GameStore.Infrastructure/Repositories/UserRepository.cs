using GameStore.Core.Exceptions;
using GameStore.Infrastructure.Context;
using GameStore.Data.Entities;
using GameStore.Infrastructure.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
#region Fields

    private readonly AppDbContext _db;

#endregion
#region Constructor




    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

#endregion
#region Public Methods




    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<User?> GetByCredentialsAsync(string email, string username, CancellationToken cancellationToken = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Email == email && u.Username == username, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Users.AnyAsync(u => u.Id == id, cancellationToken);

    public Task<bool> ExistsByEmailAsync(string email, Guid? excludeUserId = null, CancellationToken cancellationToken = default) =>
        _db.Users.AnyAsync(u => u.Email == email && (!excludeUserId.HasValue || u.Id != excludeUserId.Value), cancellationToken);

    public Task<bool> ExistsByUsernameAsync(string username, Guid? excludeUserId = null, CancellationToken cancellationToken = default) =>
        _db.Users.AnyAsync(u => u.Username == username && (!excludeUserId.HasValue || u.Id != excludeUserId.Value), cancellationToken);

    public async Task<Guid> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await _db.Users.AddAsync(user, cancellationToken);
        return user.Id;
    }

    public Task<bool> UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        _db.Users.Update(user);
        return Task.FromResult(true);
    }

    public async Task UpdatePasswordAsync(Guid userId, string passwordHash, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
            throw new NotFoundException("User not found");

        user.PasswordHash = passwordHash;
    }



#endregion
}
