using LibraryMVC.Infrastructure.Contexts;
using LibraryMVC.Infrastructure.Models;
using LibraryMVC.Infrastructure.Queries;
using LibraryMVC.Infrastructure.Queries.Abstracts;
using LibraryMVC.Infrastructure.Services.Abstracts;

namespace LibraryMVC.Infrastructure.Services;

public class BookQueryService : IBookQueryService
{
    private readonly IBookQuery _query;

    public BookQueryService(IBookQuery query)
    {
        _query = query;
    }

    public Task<Book?> GetById(LibraryContext context, int id) => _query.GetById(context, id);

    public Task<IReadOnlyCollection<Book>> GetAll(LibraryContext context) => _query.GetAll(context);

    public Task<IReadOnlyCollection<BookIndexQueryResult>> GetIndex(
        LibraryContext context) => _query.GetIndex(context);
}
