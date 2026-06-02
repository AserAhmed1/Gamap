namespace GameStore.Core.Features.Users.Responses;
public class UserProfileDto
{
#region Properties
    public Guid Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public string? AvatarUrl { get; set; }





#endregion
}
