namespace GameStore.Web.Models;

public class ApiResponse<T>
{
#region Properties
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public object? Errors { get; set; }





#endregion
}
public class PaginatedResult<T>
{
#region Properties
    public List<T> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }





#endregion
}
public class GameDto
{
#region Properties
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string CoverImageUrl { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Platform { get; set; }
    public string? VideoUrl { get; set; }
    public string? MinOs { get; set; }
    public string? MinCpu { get; set; }
    public string? MinRam { get; set; }
    public string? MinGpu { get; set; }
    public string? MinStorage { get; set; }
    public string? RecOs { get; set; }
    public string? RecCpu { get; set; }
    public string? RecRam { get; set; }
    public string? RecGpu { get; set; }
    public string? RecStorage { get; set; }





#endregion
}
public class GameDetailDto
{
#region Properties
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string CoverImageUrl { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Platform { get; set; }
    public string? VideoUrl { get; set; }
    public string? MinOs { get; set; }
    public string? MinCpu { get; set; }
    public string? MinRam { get; set; }
    public string? MinGpu { get; set; }
    public string? MinStorage { get; set; }
    public string? RecOs { get; set; }
    public string? RecCpu { get; set; }
    public string? RecRam { get; set; }
    public string? RecGpu { get; set; }
    public string? RecStorage { get; set; }





#endregion
}
public class UserProfileDto
{
#region Properties
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? AvatarUrl { get; set; }
    public string? Token { get; set; }





#endregion
}
public class OrderDto
{
#region Properties
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime OrderedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<OrderItemDto> OrderItems { get; set; } = [];





#endregion
}
public class OrderItemDto
{
#region Properties
    public Guid GameId { get; set; }
    public string GameTitle { get; set; } = string.Empty;
    public decimal PriceAtPurchase { get; set; }





#endregion
}
public class LibraryGameDto
{
#region Properties
    public Guid GameId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? Category { get; set; }
    public string? Platform { get; set; }
    public decimal Price { get; set; }
    public DateTime AcquiredAt { get; set; }
    public string? MinRam { get; set; }
    public string? MinGpu { get; set; }
    public string? MinCpu { get; set; }
    public string? MinOs { get; set; }
    public string? MinStorage { get; set; }
    public string? PlayUrl { get; set; }
    public string? DownloadUrl { get; set; }





#endregion
}
public class RegisterUserRequest
{
#region Properties
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;





#endregion
}
public class LoginUserRequest
{
#region Properties
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;





#endregion
}
public class ResetPasswordRequest
{
#region Properties
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;





#endregion
}
public class UpdateUserRequest
{
#region Properties
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }





#endregion
}
public class BuyGameRequest
{
#region Properties
    public Guid UserId { get; set; }
    public List<Guid> GameIds { get; set; } = [];





#endregion
}
public class WishlistItemRequest
{
#region Properties
    public Guid UserId { get; set; }
    public Guid GameId { get; set; }





#endregion
}
