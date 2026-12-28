using DotnetBookstoreApi.Api.Enums;

namespace DotnetBookstoreApi.Api.Communication.Responses;

public class ResponseShortBookJson
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public BookGenre Genre { get; set; }
    public decimal Price { get; set; }
}