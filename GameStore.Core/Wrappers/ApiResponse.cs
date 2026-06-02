namespace GameStore.Core.Wrappers;

public class ApiResponse<T>
{
#region Properties

    public string Status { get; set; } = null!;
    public string Message { get; set; } = null!;
    public T? Data { get; set; }
    public object? Errors { get; set; }

#endregion
#region Factory Methods




    public static ApiResponse<T> Success(T data, string message = "OK")
        => new() { Status = "success", Message = message, Data = data };

    public static ApiResponse<T> Fail(string message, object? errors = null)
        => new() { Status = "error", Message = message, Errors = errors };



#endregion
}
