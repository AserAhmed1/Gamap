namespace GameStore.Core.Wrappers;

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
