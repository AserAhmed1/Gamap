using GameStore.Core.Wrappers;
using MediatR;

namespace GameStore.Core.Features.Games.Commands;

public class UpdateGameCommand : IRequest<ApiResponse<bool>>
{
    #region Properties

    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int CategoryId { get; set; }

    #endregion
}
