namespace library.Entities;

public class Book
{
    public int Id { get; set; }
    public Author Author { get; set; } = null!;

    public required int AuthorId { get; set; }

    public required string Isbn { get; set; }

    public int? PublishedYear { get; set; }

    public decimal Price { get; set; }

    public int AvailableCopies { get; set; }

    public int TotalCopies { get; set; }
    public required string Title { get; set; }

    public List<Genre> Genres {get; set;} = [];
}
