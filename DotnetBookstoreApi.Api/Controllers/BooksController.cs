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
    public async Task<IActionResult> GetAll(
        [FromQuery] RequestFilterBookJson filter
    )
    {
        var books = await _bookService.GetAll(filter);
        return Ok(books);
    }


    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResponseBookJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var book = await _bookService.GetById(id);

        if (book == null)
        {
            return NotFound(new ResponseErrorJson
            {
                Errors = ["Book not found"]
            });
        }

        return Ok(book);
    }


    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] RequestUpdateBookJson request)
    {
        var validationResult = await _updateBookValidator.ValidateAsync(request);

        List<string> errorMessages = [];

        if (!validationResult.IsValid)
        {
            errorMessages.AddRange(validationResult.Errors.Select(error => error.ErrorMessage).ToList());

            return BadRequest(new ResponseErrorJson
            {
                Errors = errorMessages
            });
        }

        try
        {
            await _bookService.Update(id, request);
        }
        catch (KeyNotFoundException)
        {
            errorMessages.Add("Book not found");
        }

        if (errorMessages.Count > 0)
        {
            return NotFound(new ResponseErrorJson
            {
                Errors = errorMessages
            });
        }

        return NoContent();
    }


    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var deleted = await _bookService.Delete(id);

        if (!deleted)
        {
            return NotFound(new ResponseErrorJson
            {
                Errors = ["Book not found"]
            });
        }

        return NoContent();
    }
}