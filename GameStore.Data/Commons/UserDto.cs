namespace GameStore.Data.Commons;

public class UserDto
{
#region Properties

    public Guid Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string? AvatarUrl { get; set; }
    public string? Token { get; set; }
    public DateTime CreatedAt { get; set; }



#endregion
}
