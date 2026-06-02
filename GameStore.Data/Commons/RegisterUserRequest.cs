namespace GameStore.Data.Commons;

public class RegisterUserRequest
{
#region Properties

    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string Password { get; set; } = null!;



#endregion
}
