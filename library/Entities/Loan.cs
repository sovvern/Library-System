namespace library.Entities;

public class Loan
{
    public int Id {get; set;}

    public Book Book {get; set;} = null!;

    public Member Member {get; set;} = null!;
    
    public required int BookId {get; set;}

    public required int MemberId {get; set;}

    public DateTime BorrowedAtUtc {get; set;} 

    public DateTime DueAtUtc {get; set;}

    public DateTime? ReturnedAtUtc {get; set;}    
}