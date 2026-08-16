using LibraryMVC.Infrastructure.Contexts;
using LibraryMVC.Infrastructure.Models;
using LibraryMVC.Infrastructure.Queries.Abstracts;
using LibraryMVC.Infrastructure.Services.Abstracts;

namespace LibraryMVC.Infrastructure.Services;

public class BookQueryService: IQueryService<Book>
{
    private readonly IQuery<Book> _query;

    public BookQueryService(IQuery<Book> query)
    {
        _query = query;
    }

    public async Task<Book?> GetById(LibraryContext context, int id)
    {
        return await _query.GetById(context, id);
    }

    public async Task<IReadOnlyCollection<Book>> GetAll(LibraryContext context)
    {
        return await _query.GetAll(context);
    }
}