using DotnetBookstoreApi.Api.Communication.Requests;
using DotnetBookstoreApi.Api.Services.Books;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace DotnetBookstoreApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(
    IBookService _bookService,
    IValidator<RequestCreateBookJson> _createBookValidator,
    IValidator<RequestUpdateBookJson> _updateBookValidator
) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var books = await _bookService.GetAll();
        return Ok(books);
    }
}