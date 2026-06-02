namespace GameStore.Infrastructure.Abstracts;

public interface IUnitOfWork
{
    #region Members
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    #endregion
}
