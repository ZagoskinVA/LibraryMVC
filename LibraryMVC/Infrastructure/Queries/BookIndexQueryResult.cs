namespace LibraryMVC.Infrastructure.Queries;

public class BookIndexQueryResult
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Genre { get; set; }
    public int? PublishYear { get; set; }
    public string? XmlNodeName { get; set; }
    public string? XmlNodeValue { get; set; }
}
