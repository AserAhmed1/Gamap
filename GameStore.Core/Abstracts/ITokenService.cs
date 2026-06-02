using GameStore.Data.Entities;

namespace GameStore.Service.Abstracts;

public interface ITokenService
{
    #region Members

    string GenerateToken(User user);
    #endregion
}
