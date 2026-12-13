namespace library.Entities;

public class Member{
    public int Id {get; set;}
    public required string FullName {get; set;}
    public required string Email {get; set;}
    public DateTime JoinedAtUtc {get; set;} = DateTime.UtcNow;

    public List<Loan> Loans {get; set;} = [];

}