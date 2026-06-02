namespace GameStore.Core.Wrappers;

public class PaginationRequest
{
#region Properties

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;



#endregion
}
