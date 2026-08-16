namespace LibraryMVC.Models;

public class BookViewModel
{
    public int Id { get; set; }

    public string Title { get; set; }

    public string Author { get; set; }

    public int? PublishYear { get; set; }

    public string ISBN { get; set; }

    public string Genre { get; set; }

    public int? Pages { get; set; }
    
    public string Contents { get; set; }
}