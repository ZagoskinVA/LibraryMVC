using LibraryMVC.Infrastructure.Contexts;
using LibraryMVC.Infrastructure.Helpers;
using LibraryMVC.Infrastructure.Models;
using LibraryMVC.Infrastructure.Services.Abstracts;
using LibraryMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMVC.Controllers;

public class BookController : Controller
{
    private readonly LibraryContext _context;
    private readonly IMutationService<Book> _mutationService;
    private readonly IQueryService<Book> _queryService;

    public BookController(LibraryContext context, IMutationService<Book> mutationService, IQueryService<Book> queryService)
    {
        _context = context;
        _mutationService = mutationService;
        _queryService = queryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var books = await _queryService.GetAll(_context);
        return View(books.Select(ToViewModel).ToList());
    }

    [HttpGet]
    public IActionResult Create() => View(new BookViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _mutationService.Add(_context, ToBook(model));
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _queryService.GetById(_context, id);
        return book is null ? NotFound() : View(ToViewModel(book));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _queryService.GetById(_context, id);
        return book is null ? NotFound() : View(ToViewModel(book));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        if (await _queryService.GetById(_context, id) is null)
            return NotFound();

        await _mutationService.Update(_context, ToBook(model));
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditContents(int id, BookViewModel model)
    {
        var book = await _queryService.GetById(_context, id);
        if (book is null)
            return NotFound();

        book.Contents = model.Contents;
        await _mutationService.Update(_context, book);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _queryService.GetById(_context, id) is null)
            return NotFound();

        await _mutationService.Delete(_context, id);
        return RedirectToAction(nameof(Index));
    }

    private static BookViewModel ToViewModel(Book book) => new()
    {
        Id = book.Id,
        Title = book.Title,
        Author = book.Author,
        PublishYear = book.PublishYear,
        ISBN = book.ISBN,
        Genre = book.Genre,
        Pages = book.Pages,
        Contents = BookHelper.HtmlFromXml(book.Contents)
    };

    private static Book ToBook(BookViewModel model) => new()
    {
        Id = model.Id,
        Title = model.Title,
        Author = model.Author,
        PublishYear = model.PublishYear,
        ISBN = model.ISBN,
        Genre = model.Genre,
        Pages = model.Pages,
        Contents = model.Contents
    };
}
