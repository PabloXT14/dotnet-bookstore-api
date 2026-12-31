namespace DotnetBookstoreApi.Api.Exceptions;

public abstract class BaseException : SystemException
{
    public abstract int StatusCode { get; }
    public abstract List<string> GetErrors();

    protected BaseException(string message) : base(message)
    {
    }
}