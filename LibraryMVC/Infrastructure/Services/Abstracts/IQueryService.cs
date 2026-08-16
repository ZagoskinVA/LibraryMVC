using LibraryMVC.Infrastructure.Contexts;
using LibraryMVC.Infrastructure.Queries;

namespace LibraryMVC.Infrastructure.Services.Abstracts;

public interface IQueryService<T> where T : class
{
    Task<T?> GetById(LibraryContext context, int id);
    Task<IReadOnlyCollection<T>> GetAll(LibraryContext context);
}

public interface IBookQueryService : IQueryService<Infrastructure.Models.Book>
{
    Task<IReadOnlyCollection<BookIndexQueryResult>> GetIndex(
        LibraryContext context);
}
