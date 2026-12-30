using DotnetBookstoreApi.Api.Communication.Requests;
using DotnetBookstoreApi.Api.Communication.Responses;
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
    [HttpPost]
    [ProducesResponseType(typeof(ResponseCreateBookJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] RequestCreateBookJson request)
    {
        var validationResult = await _createBookValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            var errorMessages = validationResult.Errors.Select(error => error.ErrorMessage).ToList();

            return BadRequest(new ResponseErrorJson
            {
                Errors = errorMessages
            });
        }

        try
        {
            var result = await _bookService.Create(request);

            return Created(string.Empty, result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ResponseErrorJson
            {
                Errors = [ex.Message]
            });
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ResponseShortBookJson>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var books = await _bookService.GetAll();
        return Ok(books);
    }
}