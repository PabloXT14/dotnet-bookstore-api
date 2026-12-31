using DotnetBookstoreApi.Api.Communication.Requests;
using DotnetBookstoreApi.Api.Communication.Responses;

namespace DotnetBookstoreApi.Api.Services.Books;

public interface IBookService
{
    Task<ResponseCreateBookJson> Create(RequestCreateBookJson request);
    Task<List<ResponseShortBookJson>> GetAll(RequestFilterBookJson filter);
    Task<ResponseBookJson?> GetById(Guid id);
    Task Update(Guid id, RequestUpdateBookJson request);
    Task<bool> Delete(Guid id);
}