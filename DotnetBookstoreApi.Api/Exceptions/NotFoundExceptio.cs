using System.Net;

namespace DotnetBookstoreApi.Api.Exceptions;

public class NotFoundException : BaseException
{
    public override int StatusCode => (int)HttpStatusCode.NotFound;

    public NotFoundException(string message) : base(message)
    {
    }

    public override List<string> GetErrors()
    {
        return [Message];
    }
}