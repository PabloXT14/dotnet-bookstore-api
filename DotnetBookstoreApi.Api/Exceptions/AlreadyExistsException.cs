using System.Net;

namespace DotnetBookstoreApi.Api.Exceptions;

public class AlreadyExistsException : BaseException
{
    public override int StatusCode => (int)HttpStatusCode.Conflict;

    public AlreadyExistsException(string message) : base(message)
    {
    }

    public override List<string> GetErrors()
    {
        return [Message];
    }
}