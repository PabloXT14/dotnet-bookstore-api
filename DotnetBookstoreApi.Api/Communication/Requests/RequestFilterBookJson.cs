using DotnetBookstoreApi.Api.Enums;

namespace DotnetBookstoreApi.Api.Communication.Requests;

public class RequestFilterBookJson
{
    public string? Title { get; set; }

    public string? Author { get; set; }

    public BookGenre? Genre { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }
}