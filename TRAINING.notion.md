# 📚 .NET Training: Library API

Learn dependency injection, EF Core and SQL querying by building a small API from zero. Do every task yourself. When you finish a level, get it reviewed.

## 🗺️ Overview

| Level | Topic | Tasks |
|---|---|---|
| 0 | Setup from zero | 7 |
| 1 | Dependency injection drills | 7 |
| 2 | INSERT | 7 |
| 3 | SELECT basics | 13 |
| 4 | Relationships and JOINs | 10 |
| 5 | Aggregates and GROUP BY | 9 |
| 6 | UPDATE and DELETE | 8 |
| 7 | Business logic and transactions | 4 |
| 8 | Refactor into layers | 4 |

## 🧱 The data model

A library has every relationship type: one-to-many, many-to-many, nullable fields, dates and money.

```
Author   1 ──── * Book * ──── * Genre
                   1
                   │
                   *
Member 1 ──── *  Loan
```

| Entity | Fields |
|---|---|
| **Author** | `Id`, `Name`, `Country`, `BirthYear` |
| **Book** | `Id`, `Title`, `Isbn` (unique), `PublishedYear`, `Price` (decimal), `TotalCopies`, `AvailableCopies`, `AuthorId` |
| **Genre** | `Id`, `Name` (unique) |
| **Member** | `Id`, `FullName`, `Email` (unique), `JoinedAtUtc` |
| **Loan** | `Id`, `BookId`, `MemberId`, `BorrowedAtUtc`, `DueAtUtc`, `ReturnedAtUtc` (null = not returned yet) |

## 📏 Rules for every query task

1. **Write the raw SQL first** in pgAdmin or psql and run it.
2. **Then write the LINQ** version in C#.
3. **Turn on SQL logging** (Level 0) and compare EF's SQL with yours.
4. **Test it** with a `.http` file (REST Client extension in VS Code).
5. **Try for 10 minutes** before looking anything up. Then look up **only the one method you're stuck on**.

## ⏱️ Pacing

- Levels 0–1 in the first session.
- Levels 3–5 are the core. **Don't skip the "do it twice" tasks**: the repetition is what makes it stick.
- Stuck for over 30 minutes? Send your attempt and the error, and ask for a hint, not the answer.
- Keep a `NOTES.md`. After each level, write 3 things you learned in your own words.

---

## 🛠️ Level 0: Setup from zero

- [x] **0.1** Create the solution and web API project
    - `dotnet new sln`, `dotnet new webapi`, `dotnet sln add`
    - One project for now. You split it into layers in Level 8.
- [ ] **0.2** Add the EF Core packages and tool
    - Packages: `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`
    - Tool: `dotnet tool install --global dotnet-ef`
- [ ] **0.3** Create the 5 entity classes in `Entities/`
    - Use `required` and `?` correctly.
    - Navigation properties: `Book.Author`, `Author.Books`, `Book.Genres`, `Genre.Books`, `Loan.Book`, `Loan.Member`, `Member.Loans`
- [ ] **0.4** Create `LibraryDbContext`
    - A `DbSet` for each entity.
    - Connection string in `appsettings.Development.json`.
    - Register the context in `Program.cs`.
- [ ] **0.5** Configure the model in `OnModelCreating`
    - Unique indexes on `Isbn`, `Email` and `Genre.Name`
    - `Price` as `decimal(10,2)`
    - Max length on `Title` and `Name`
- [ ] **0.6** Create and apply the first migration
    - Open the database. Check the tables, foreign keys and the Book↔Genre join table.
- [ ] **0.7** Turn on SQL logging in `appsettings.Development.json`
    - `"Microsoft.EntityFrameworkCore.Database.Command": "Information"`
    - This shows every SQL statement EF runs.

> ✅ **Done when:** the app starts and the database has 6 tables (5 plus the join table).

---

## 💉 Level 1: Dependency injection drills (no database)

These isolate DI so you understand it before the database is involved.

- [ ] **1.1** `IClock` and `GET /time`
    - `IClock` has a `DateTime UtcNow { get; }` property. `SystemClock` implements it.
    - Register it, inject it into the endpoint, return the time.
- [ ] **1.2** Swap implementations
    - `IGreetingService` with `EnglishGreeting` and `ArabicGreeting`.
    - Register one, test it, then switch by changing **only the registration line**. That's the point of interfaces.
- [ ] **1.3** Lifetime experiment
    - `OperationIdService` generates a `Guid` in its constructor.
    - Register it 3 ways under 3 interfaces: `ISingletonOp`, `IScopedOp`, `ITransientOp`.
    - In one endpoint, inject **each one twice**, plus a helper service that injects them too. Return all the Guids.
    - Call the endpoint twice. Explain why some Guids match and others don't.
- [ ] **1.4** Service depending on a service
    - `IDueDateCalculator` injects `IClock` and returns `UtcNow + 14 days`.
    - Notice you never wrote `new` for either one.
- [ ] **1.5** Break it on purpose
    - Register `IDueDateCalculator` as **Singleton** and `IClock` as **Scoped**. Run it and read the error.
    - Fix it, and write down the rule in one sentence.
- [ ] **1.6** Options pattern
    - In `appsettings.json`: `"LibrarySettings": { "LoanDays": 14, "MaxLoansPerMember": 3 }`
    - Create a `LibrarySettings` class and bind it with `builder.Services.Configure<LibrarySettings>(...)`.
    - Inject `IOptions<LibrarySettings>` into the calculator in place of the hard-coded 14.
- [ ] **1.7** Registration extension method
    - Move all registrations into `public static IServiceCollection AddLibraryServices(this IServiceCollection services)`, like `AddInfrastructure` in the Orders project.
    - `Program.cs` should then have one line for them.

> ✅ **Done when:** you can explain Singleton, Scoped and Transient without notes.

---

## ➕ Level 2: INSERT (sending data to the database)

Always accept a **request DTO** (a `record`), never the entity. Return a **response DTO**.

- [ ] **2.1** `POST /authors`
    - Accept `CreateAuthorRequest`, map it to `Author`, then `Add` + `SaveChangesAsync`.
    - Return `201 Created` with the new Id. Check that the Id was filled in after saving.
- [ ] **2.2** `POST /genres`
    - Same as 2.1, but **without looking at 2.1**.
- [ ] **2.3** `POST /members`
    - Set `JoinedAtUtc` from your injected `IClock`, not from the request.
- [ ] **2.4** `POST /books` with an `AuthorId`
    - If the author doesn't exist, return `400`. Check first with `AnyAsync`.
- [ ] **2.5** `POST /books` with a list of `GenreIds`
    - Load those genres and attach them to `book.Genres`. Check the join table afterwards.
- [ ] **2.6** Duplicates
    - Post the same ISBN twice. Read the exception and find its type.
    - Handle it two ways: (a) check first with `AnyAsync`, (b) catch `DbUpdateException`.
    - Which one is safe when two requests arrive at the same moment?
- [ ] **2.7** Seed endpoint `POST /dev/seed`
    - `AddRange` 10 authors, 6 genres, 40 books, 15 members and 60 loans (some returned, some overdue, some active).
    - One `SaveChangesAsync`. You need this data for everything below.

---

## 🔍 Level 3: SELECT basics (getting data from the database)

Use `AsNoTracking()` on every read, and return DTOs with `Select`.

### By id / single row

- [ ] **3.1** `GET /authors/{id}`
    - Return `404` if missing (`FirstOrDefaultAsync`).
- [ ] **3.2** `GET /books/{id}` with `FindAsync`
    - What's the difference from 3.1?
- [ ] **3.3** `GET /members/by-email/{email}` with `SingleOrDefaultAsync`
    - Why `Single` here?

### Filtering (WHERE)

- [ ] **3.4** Books published after a year
    - `GET /books?minYear=2000`
- [ ] **3.5** Books under a price that are available
    - Two conditions: price and `AvailableCopies > 0`.
- [ ] **3.6** Authors from a list of countries
    - `?countries=Jordan,Egypt`. SQL: `IN`. LINQ: `.Contains`.
- [ ] **3.7** Case-insensitive title search
    - `?search=harry`. Try `Contains`, then `EF.Functions.ILike`. Compare the SQL.
- [ ] **3.8** ⭐ Optional filters
    - One `GET /books` endpoint with optional `minYear`, `maxPrice`, `authorId` and `search`.
    - Build the query step by step: `if (x is not null) query = query.Where(...)`
    - **The most common real-world pattern.**

### Sorting and paging

- [ ] **3.9** Sort books by price descending, then by title
- [ ] **3.10** Dynamic sorting
    - `?sortBy=title|price|year&desc=true`
- [ ] **3.11** Paging
    - `?page=2&pageSize=10` with `Skip`/`Take`.
    - Return `{ items, totalCount, page, pageSize }`. This needs two queries.

### Existence and counts

- [ ] **3.12** `GET /members/{id}/has-overdue`
    - Returns a bool (`AnyAsync`).
- [ ] **3.13** `GET /stats/counts`
    - Number of books, authors and active loans (`CountAsync` ×3).

---

## 🔗 Level 4: Relationships and JOINs

- [ ] **4.1** `GET /books/{id}` with the author's name, **twice**
    - (a) with `Include`
    - (b) with `Select(b => new { b.Title, AuthorName = b.Author.Name })`
    - Compare the SQL. Which one fetches less data?
- [ ] **4.2** `GET /authors/{id}` with all their books
- [ ] **4.3** `GET /books/{id}` with its genre names (many-to-many)
- [ ] **4.4** `GET /members/{id}/loans` with book title and author name
    - Two levels deep: try both `ThenInclude` and projection.
- [ ] **4.5** Filter by related data
    - All books in the genre "Fantasy".
- [ ] **4.6** Authors with at least one "Fantasy" book
    - `Any` inside `Where`.
- [ ] **4.7** LEFT JOIN idea
    - Authors with **zero** books.
- [ ] **4.8** Members who have **never** borrowed anything
- [ ] **4.9** Overdue report
    - Active loans where `DueAtUtc < now`, with member email, book title and days overdue.
- [ ] **4.10** 4.9 as raw SQL
    - `context.Database.SqlQuery<OverdueDto>($"...")`
    - Use the interpolated version, never string concatenation. Concatenating values into SQL allows SQL injection.

---

## 📊 Level 5: Aggregates and GROUP BY

Write the SQL by hand first for every task in this level.

- [ ] **5.1** Average, cheapest and most expensive book price
    - `AverageAsync`, `MinAsync`, `MaxAsync`
- [ ] **5.2** Total inventory value
    - `Sum(Price * TotalCopies)`
- [ ] **5.3** Books per author
    - `GroupBy` → `Select(g => new { g.Key, Count = g.Count() })`
- [ ] **5.4** Books per genre (via many-to-many)
- [ ] **5.5** Top 5 most-borrowed books of all time
- [ ] **5.6** Top 3 members by loans this year
- [ ] **5.7** Authors with more than 3 books
    - `HAVING` in SQL: a `Where` **after** the `GroupBy`.
- [ ] **5.8** Loans per month for the last 12 months
- [ ] **5.9** Average price per genre, highest first

---

## ✏️ Level 6: UPDATE and DELETE

- [ ] **6.1** `PUT /authors/{id}`
    - Load tracked, change the properties, `SaveChangesAsync`.
    - Look at the SQL: does it update every column or only the changed ones?
- [ ] **6.2** `PATCH /books/{id}/price`
    - Change only the price.
- [ ] **6.3** 6.2 with `ExecuteUpdateAsync`
    - Without loading the entity. Compare the number of SQL statements.
- [ ] **6.4** `POST /books/raise-prices?genre=Fantasy&percent=10`
    - Raise prices for a whole group in one `ExecuteUpdateAsync`.
- [ ] **6.5** `PUT /books/{id}/genres`
    - Replace the genre list: load with `Include(Genres)`, clear, add the new ones.
    - Watch the join-table SQL.
- [ ] **6.6** `DELETE /genres/{id}` with `Remove`
    - Then delete an author who **has books**. What happens?
    - Read about `OnDelete` (`Cascade`, `Restrict`) and choose deliberately.
- [ ] **6.7** `DELETE /loans/returned-before?date=...`
    - Delete old history with `ExecuteDeleteAsync`. Return how many rows were deleted.
- [ ] **6.8** Soft delete
    - Add `IsDeleted` to `Member`. `DELETE /members/{id}` sets it instead of removing the row.
    - Add a global query filter `HasQueryFilter(m => !m.IsDeleted)`. Confirm deleted members disappear from every query.
    - Find how to bypass the filter.

---

## 🔒 Level 7: Business logic and transactions

- [ ] **7.1** `POST /loans` (borrow a book)
    - 1. Check the member exists and isn't deleted.
    - 2. Check the book has `AvailableCopies > 0`.
    - 3. Check the member has fewer than `MaxLoansPerMember` active loans (options from 1.6).
    - 4. Create the loan, with `DueAtUtc` from `IDueDateCalculator`.
    - 5. Decrease `AvailableCopies`.
    - Use **one** `SaveChangesAsync`. Explain why that's already atomic.
- [ ] **7.2** `POST /loans/{id}/return`
    - Set `ReturnedAtUtc` and increase `AvailableCopies`.
    - Returning the same loan twice must not increase the count twice.
- [ ] **7.3** 7.1 with `ExecuteUpdateAsync` for the stock decrement
    - Now you **need** an explicit transaction: `BeginTransactionAsync`, like `RefreshTokenService` in the Orders project.
- [ ] **7.4** Race condition
    - 1 copy left, two people borrow at the same time.
    - Conditional decrement: `Where(b => b.Id == id && b.AvailableCopies > 0).ExecuteUpdateAsync(...)`
    - 0 rows affected → return `409 Conflict`.

---

## 🏗️ Level 8: Refactor into layers (DI again, at scale)

- [ ] **8.1** Move database code into services
    - `BookService`, `AuthorService`, `LoanService` and so on, each behind an interface. Endpoints only call services.
- [ ] **8.2** Split into 4 projects, like the Orders app
    - `Library.Domain` (entities), `Library.Application` (interfaces, DTOs, services), `Library.Infrastructure` (DbContext, repositories), `Library.Api`
    - References: Api → Infrastructure → Application → Domain
- [ ] **8.3** One `AddXxx()` registration extension method per layer
- [ ] **8.4** Test the swap
    - Write an `InMemoryAuthorRepository` with a `List<Author>`. Register it in place of the EF one.
    - Confirm the endpoints still work without changes.
