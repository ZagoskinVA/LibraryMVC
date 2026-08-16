using LibraryMVC.Infrastructure.Contexts;
using LibraryMVC.Infrastructure.Helpers;
using LibraryMVC.Infrastructure.Models;
using LibraryMVC.Infrastructure.Repositories.Abstracts;
using LibraryMVC.Infrastructure.Services.Abstracts;

namespace LibraryMVC.Infrastructure.Services;

public class BookMutationService: IMutationService<Book>
{
    private readonly IRepository<Book> _bookRepository;

    public BookMutationService(IRepository<Book> bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task Add(LibraryContext context, Book book)
    {
        book.Contents = BookHelper.XmlFromHtml(book.Contents);
        await _bookRepository.Add(context, book);
    }

    public async Task Update(LibraryContext context, Book book)
    {
        book.Contents = BookHelper.XmlFromHtml(book.Contents);
        await _bookRepository.Update(context, book);
    }

    public async Task Delete(LibraryContext context, int id)
    {
        await _bookRepository.Delete(context, id);
    }
}