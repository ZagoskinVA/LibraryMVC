using LibraryMVC.Infrastructure.Contexts;

namespace LibraryMVC.Infrastructure.Services.Abstracts;

public interface IQueryService<T> where T: class
{
    Task<T?> GetById(LibraryContext context, int id);
    Task<IReadOnlyCollection<T>> GetAll(LibraryContext context);
}