using System.ComponentModel.DataAnnotations;

namespace GameStore.Web.Models;

public class LoginViewModel
{
#region Properties
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Username { get; set; } = string.Empty;
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;






#endregion
}
public class RegisterViewModel
{
#region Properties
    [Required]
    public string Username { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
    [Required]
    public string DisplayName { get; set; } = string.Empty;






#endregion
}
public class ResetPasswordViewModel
{
#region Properties
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Username { get; set; } = string.Empty;
    [Required]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;






#endregion
}
public class ProfileEditViewModel
{
#region Properties
    public Guid UserId { get; set; }

    [Required]
    public string Username { get; set; } = string.Empty;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string DisplayName { get; set; } = string.Empty;






#endregion
}
public class DashboardViewModel
{
#region Properties
    public Guid? CurrentUserId { get; set; }
    public string? CurrentDisplayName { get; set; }
    public List<GameDto> Games { get; set; } = [];
    public HashSet<Guid> WishlistGameIds { get; set; } = [];
    public string? Message { get; set; }






#endregion
}
