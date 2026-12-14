using library.Entities;
using Microsoft.EntityFrameworkCore;


namespace library.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Member> Members => Set<Member>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>().Property(a => a.Name).HasMaxLength(50);
        modelBuilder.Entity<Book>().HasIndex(b => b.Isbn).IsUnique();
        modelBuilder.Entity<Book>().Property(b => b.Price).HasPrecision(10,2);
        modelBuilder.Entity<Book>().Property(b => b.Title).HasMaxLength(80);
        modelBuilder.Entity<Genre>().HasIndex(g => g.Name).IsUnique();
        modelBuilder.Entity<Genre>().Property(g => g.Name).HasMaxLength(50);
        modelBuilder.Entity<Member>().HasIndex(m => m.Email).IsUnique();
    }

}
