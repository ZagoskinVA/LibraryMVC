using LibraryMVC.Infrastructure.Contexts;

namespace LibraryMVC.Infrastructure.Services.Abstracts;

public interface IMutationService<T> where T : class
{
    Task Add(LibraryContext context, T book);
    Task Update(LibraryContext context, T book);
    Task Delete(LibraryContext context, int id);
}