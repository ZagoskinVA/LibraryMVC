using LibraryMVC.Infrastructure.Contexts;
using LibraryMVC.Infrastructure.Models;

namespace LibraryMVC.Infrastructure.Queries.Abstracts;

public interface IBookQuery : IQuery<Book>
{
    Task<IReadOnlyCollection<BookIndexQueryResult>> GetIndex(
        LibraryContext context);
}
