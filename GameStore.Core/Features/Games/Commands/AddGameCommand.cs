using GameStore.Data.Commons;

namespace GameStore.Core.Features.Games.Commands;

public class AddGameCommand
{
    public CreateGameRequest Request { get; set; } = null!;
}