using LibraryMVC.Infrastructure.Contexts;

namespace LibraryMVC.Infrastructure.Queries.Abstracts;

public interface IQuery<T> where T: class
{
    Task<T?> GetById(LibraryContext context, int id);
    Task<IReadOnlyCollection<T>> GetAll(LibraryContext context);
}