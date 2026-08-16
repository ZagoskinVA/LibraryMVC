using LibraryMVC.Infrastructure.Contexts;

namespace LibraryMVC.Infrastructure.Repositories.Abstracts;

public interface IRepository<T> where T: class
{

    Task Add(LibraryContext context, T book);
    Task Update(LibraryContext context, T book);
    Task Delete(LibraryContext context, int id);
}