using System.Data;
using LibraryMVC.Infrastructure.Contexts;
using LibraryMVC.Infrastructure.Models;
using LibraryMVC.Infrastructure.Queries.Abstracts;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LibraryMVC.Infrastructure.Queries;

public class BookQuery: IBookQuery
{
    public async Task<Book?> GetById(LibraryContext context, int id)
    {
        var books =  await context.Books.FromSqlRaw(
            "EXEC GetBookById @Id",
            new SqlParameter("@Id", SqlDbType.Int) { Value = id }).ToListAsync();
        return books.FirstOrDefault();
    }

    public async Task<IReadOnlyCollection<Book>> GetAll(LibraryContext context)
    {
        return await context.Books.FromSqlRaw("EXEC GetBooks").ToListAsync();
    }

    public async Task<IReadOnlyCollection<BookIndexQueryResult>> GetIndex(
        LibraryContext context)
    {
        const string sql = """
            SELECT b.Id, b.Title, b.Author, b.Genre, b.PublishYear,
                N'metadata' AS XmlNodeName,
                CONVERT(nvarchar(max), b.Contents.query('/contents/metadata/*')) AS XmlNodeValue
            FROM dbo.Books AS b
            ORDER BY b.Title
            """;

        return await context.Database.SqlQueryRaw<BookIndexQueryResult>(sql).ToListAsync();
    }
}
