namespace GuiaSimRacing.Communication.Responses;

public class ResponseListPaginatedJson<T>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public IEnumerable<T> Items { get; set; } = [];
}
