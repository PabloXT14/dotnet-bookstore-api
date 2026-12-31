using DotnetBookstoreApi.Api.Communication.Requests;
using DotnetBookstoreApi.Api.Communication.Responses;
using DotnetBookstoreApi.Api.Data;
using DotnetBookstoreApi.Api.Entities;
using DotnetBookstoreApi.Api.Exceptions;
using DotnetBookstoreApi.Api.Validators.Book;
using Microsoft.EntityFrameworkCore;

namespace DotnetBookstoreApi.Api.Services.Books;

public class BookService : IBookService
{
    private readonly AppDbContext _dbContext;

    public BookService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ResponseCreateBookJson> Create(RequestCreateBookJson request)
    {
        await ValidateCreateBook(request);

        var exists = await _dbContext.Books.AnyAsync(book =>
            book.Title == request.Title &&
            book.Author == request.Author
        );

        if (exists)
        {
            throw new AlreadyExistsException("A book with this title and author already exists.");
        }

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Author = request.Author,
            Genre = request.Genre,
            Price = request.Price,
            Stock = request.Stock,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _dbContext.Books.Add(book);

        await _dbContext.SaveChangesAsync();

        return new ResponseCreateBookJson
        {
            Id = book.Id
        };
    }

    public async Task<List<ResponseShortBookJson>> GetAll(RequestFilterBookJson filter)
    {
        var query = _dbContext.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            query = query.Where(b => b.Title.Contains(filter.Title));
        }

        if (!string.IsNullOrWhiteSpace(filter.Author))
        {
            query = query.Where(b => b.Author.Contains(filter.Author));
        }

        if (filter.Genre.HasValue)
        {
            query = query.Where(b => b.Genre == filter.Genre);
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(b => b.Price >= filter.MinPrice);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(b => b.Price <= filter.MaxPrice);
        }

        return await query
            .OrderBy(b => b.Title)
            .Select(book => new ResponseShortBookJson
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Genre = book.Genre,
                Price = book.Price,
            })
            .ToListAsync();
    }

    public async Task<ResponseBookJson?> GetById(Guid id)
    {
        var book = await _dbContext.Books
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            throw new NotFoundException("Book not found.");
        }

        return new ResponseBookJson
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Genre = book.Genre,
            Price = book.Price,
            Stock = book.Stock,
            CreatedAt = book.CreatedAt,
            UpdatedAt = book.UpdatedAt
        };
    }

    public async Task Update(Guid id, RequestUpdateBookJson request)
    {
        await ValidateUpdateBook(request);

        var book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            throw new NotFoundException("Book not found.");
        }

        book.Title = request.Title;
        book.Author = request.Author;
        book.Genre = request.Genre;
        book.Price = request.Price;
        book.Stock = request.Stock;
        book.UpdatedAt = DateTime.Now;

        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> Delete(Guid id)
    {
        var book = await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            throw new NotFoundException("Book not found.");
        }

        _dbContext.Books.Remove(book);
        await _dbContext.SaveChangesAsync();

        return true;
    }


    // Additional methods for filtering and sorting can be added here as needed.
    private async Task ValidateCreateBook(RequestCreateBookJson request)
    {
        var result = new CreateBookValidator().Validate(request);

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }

    private async Task ValidateUpdateBook(RequestUpdateBookJson request)
    {
        var result = new UpdateBookValidator().Validate(request);

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}