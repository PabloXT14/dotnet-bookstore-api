using DotnetBookstoreApi.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace DotnetBookstoreApi.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }
}