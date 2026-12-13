namespace library.Entities;

public class Author
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public string? Country { get; set; }

    public int? BirthYear { get; set; }

    public List<Book> Books { get; set; } = [];
}
