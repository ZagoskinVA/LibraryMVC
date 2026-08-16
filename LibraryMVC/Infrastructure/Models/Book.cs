using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryMVC.Infrastructure.Models;

[Table("Books", Schema = "dbo")]
public class Book
{
    [Key]
    public int Id { get; set; }

    public string Title { get; set; }

    public string Author { get; set; }

    public int? PublishYear { get; set; }

    public string ISBN { get; set; }

    public string Genre { get; set; }

    public int? Pages { get; set; }

    [Column("Contents", TypeName = "xml")]
    public string Contents { get; set; }
}