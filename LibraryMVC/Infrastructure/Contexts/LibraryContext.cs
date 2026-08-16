using LibraryMVC.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryMVC.Infrastructure.Contexts;

public class LibraryContext: DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options): base(options)
    {
    }
    
    public DbSet<Book> Books { get; set; }
}