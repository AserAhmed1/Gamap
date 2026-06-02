using GameStore.Infrastructure.Context;
using GameStore.Infrastructure.Abstracts;

namespace GameStore.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
#region Fields

    private readonly AppDbContext _db;

#endregion
#region Constructor




    public UnitOfWork(AppDbContext db)
    {
        _db = db;
    }

#endregion
#region Public Methods




    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }



#endregion
}
