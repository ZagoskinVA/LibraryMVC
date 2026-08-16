using System.Data;
using LibraryMVC.Infrastructure.Contexts;
using LibraryMVC.Infrastructure.Models;
using LibraryMVC.Infrastructure.Repositories.Abstracts;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LibraryMVC.Infrastructure.Repositories;

public class BookRepository: IRepository<Book>
{
    public async Task Add(LibraryContext context, Book book)
    {
        await context.Database.ExecuteSqlRawAsync(
            "EXEC AddBook @Title, @Author, @PublishYear, @ISBN, @Genre, @Pages, @Contents",
            Parameters(book));
    }

    public async Task Update(LibraryContext context, Book book)
    {
        await context.Database.ExecuteSqlRawAsync(
            "EXEC UpdateBook @Id, @Title, @Author, @PublishYear, @ISBN, @Genre, @Pages, @Contents",
            Parameters(book, true));
    }

    public async Task Delete(LibraryContext context, int id)
    {
        await context.Database.ExecuteSqlRawAsync(
            "EXEC DeleteBook @Id",
            new SqlParameter("@Id", SqlDbType.Int) { Value = id });
    }

    private static SqlParameter[] Parameters(Book book, bool includeId = false)
    {
        var parameters = new[]
        {
            new SqlParameter("@Title", SqlDbType.NVarChar, 300) { Value = (object)book.Title ?? DBNull.Value },
            new SqlParameter("@Author", SqlDbType.NVarChar, 300) { Value = (object)book.Author ?? DBNull.Value },
            new SqlParameter("@PublishYear", SqlDbType.Int) { Value = (object)book.PublishYear ?? DBNull.Value },
            new SqlParameter("@ISBN", SqlDbType.NVarChar, 50) { Value = (object)book.ISBN ?? DBNull.Value },
            new SqlParameter("@Genre", SqlDbType.NVarChar, 150) { Value = (object)book.Genre ?? DBNull.Value },
            new SqlParameter("@Pages", SqlDbType.Int) { Value = (object)book.Pages ?? DBNull.Value },
            new SqlParameter("@Contents", SqlDbType.Xml) { Value = (object)book.Contents ?? DBNull.Value }
        };

        if (!includeId)
            return parameters;

        return new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = book.Id } }.Concat(parameters).ToArray();
    }
}