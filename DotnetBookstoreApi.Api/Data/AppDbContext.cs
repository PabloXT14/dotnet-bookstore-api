using DotnetBookstoreApi.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace DotnetBookstoreApi.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


        // Configure the Book entity
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(b => b.Id);

            entity.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(b => b.Author)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(b => b.Genre)
                .IsRequired();

            entity.Property(b => b.Price)
                .IsRequired()
                .HasPrecision(10, 2);

            entity.Property(b => b.Stock)
                .IsRequired();

            entity.Property(b => b.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            entity.Property(b => b.UpdatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            entity.HasIndex(book => new { book.Title, book.Author })
                .IsUnique();
        });
    }
}