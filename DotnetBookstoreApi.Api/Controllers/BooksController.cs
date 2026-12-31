using DotnetBookstoreApi.Api.Communication.Requests;
using DotnetBookstoreApi.Api.Communication.Responses;
using DotnetBookstoreApi.Api.Services.Books;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace DotnetBookstoreApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(
    IBookService _bookService
) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseCreateBookJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] RequestCreateBookJson request)
    {
        var result = await _bookService.Create(request);

        return Created(string.Empty, result);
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

        return Ok(book);
    }


    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] RequestUpdateBookJson request)
    {
        await _bookService.Update(id, request);

        return NoContent();
    }


    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        await _bookService.Delete(id);

        return NoContent();
    }
}