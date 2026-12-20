# .NET training plan: library API

A hands-on plan for learning dependency injection, EF Core and SQL querying by building a small API from zero. Do every task yourself. When you finish a level, get it reviewed.

## The project

A library is good practice because its data has every relationship type: one-to-many, many-to-many, nullable fields, dates and money.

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
| **Loan** | `Id`, `BookId`, `MemberId`, `BorrowedAtUtc`, `DueAtUtc`, `ReturnedAtUtc` (nullable: null means not returned yet) |

## Rules for every query task

1. **Write the raw SQL first** in pgAdmin or psql and run it against your database.
2. **Then write the LINQ** version in C#.
3. **Turn on SQL logging** (Level 0) and compare EF's generated SQL with yours.
4. **Test it** with a `.http` file. VS Code's REST Client extension can send requests from it.
5. Don't look anything up until you've tried for 10 minutes. Then look up **only the one method you're stuck on**.

---

## Git track (runs alongside the levels)

Simple, everyday Git only: branches, pushing, pull requests, merging and rebasing. Each task says when to do it.

**The everyday loop** (from G.2 onwards, for every piece of work):
1. `main` is always working code. Never commit to it directly.
2. Create a branch from an up-to-date `main`.
3. Make small commits with clear messages.
4. Push the branch and open a pull request (PR) on GitHub.
5. Merge the PR on GitHub, then update your local `main`.

- [x] **G.1** **Setup** (now, before finishing 0.3)
  - `git init`, then add a `.gitignore` for .NET. You saw the template for it in `dotnet new list`.
  - Check with `git status` that `bin/` and `obj/` are **not** listed. Why shouldn't they be in Git?
  - Make the first commit on `main`.
  - Create an empty repository on GitHub, then `git remote add origin <url>` and push `main`. Find the option that makes `main` track `origin/main`, so later you can just type `git push`.
- [x] **G.2** **First branch and PR** (with the rest of 0.3)
  - Create a branch for the entities, for example `feature/entities`. Find the command that creates a branch **and** switches to it.
  - Commit `Genre`, `Member` and `Loan`, push the branch, and open a PR.
  - Read your own PR's **Files changed** tab before merging, the way a reviewer would.
  - Merge it with **Create a merge commit**. Then switch to `main` locally and pull.
  - Delete the branch, locally and on GitHub.
- [x] **G.3** **Never commit secrets** (with 0.4)
  - Your connection string has a database password. Before you commit, decide how to keep it out of Git. Look up `dotnet user-secrets`.
  - Run `git log -p` on your commit and check that no password appears.
- [ ] **G.4** **Read the history** (after Level 1)
  - Run `git log --oneline --graph --all`. Find your merge commits and explain what each line shows.
- [ ] **G.5** **Three ways to merge a PR** (across Level 2)
  - Merge one PR with **Create a merge commit**, one with **Squash and merge**, and one with **Rebase and merge**.
  - After each, look at `git log --oneline --graph` on `main`. Write down how the history looks different and when you'd choose each.
- [ ] **G.6** **Rebase your branch** (during Level 3)
  - While you work on a branch, merge a different, small PR into `main`. Your branch is now behind `main`.
  - Update `main` locally, then switch to your branch and run `git rebase main`. Push again: a normal push is refused. Read why, then push with `--force-with-lease`.
  - Do it once more with `git merge main` in place of rebase. Compare the two histories.
  - Rule to remember: only rebase branches that nobody else is using.
- [ ] **G.7** **A conflict on purpose** (any time after G.6)
  - Make two branches that change the **same line** of the same file. Merge the first PR, then update the second branch from `main`.
  - Resolve the conflict once during a merge and once during a rebase. Know how to continue and how to abort each one.

✅ **Done when:** every level was finished on branches and merged through PRs, and you can explain merge vs rebase in your own words.

---

## Level 0: Setup from zero

- [x] **0.1** Create a solution and a web API project: `dotnet new sln`, `dotnet new webapi`, `dotnet sln add`. Use **one project** for now; you'll split it into layers in Level 8.
- [x] **0.2** Add the packages `Npgsql.EntityFrameworkCore.PostgreSQL` and `Microsoft.EntityFrameworkCore.Design`. Install the tool with `dotnet tool install --global dotnet-ef`.
- [x] **0.3** Create the 5 entity classes in an `Entities/` folder. Use `required` and `?` correctly. Add navigation properties: `Book.Author`, `Author.Books`, `Book.Genres`, `Genre.Books`, `Loan.Book`, `Loan.Member`, `Member.Loans`.
- [x] **0.4** Create `LibraryDbContext` with a `DbSet` for each entity. Put the connection string in `appsettings.Development.json` and register the context in `Program.cs`.
- [x] **0.5** Override `OnModelCreating` to configure:
  - unique indexes on `Isbn`, `Email` and `Genre.Name`
  - `Price` as `decimal(10,2)`
  - a max length on `Title` and `Name`
- [x] **0.6** Create and apply the first migration. Open the database and check that the tables, foreign keys and the join table for Book↔Genre all exist.
- [x] **0.7** Turn on SQL logging in `appsettings.Development.json`:
  ```json
  "Microsoft.EntityFrameworkCore.Database.Command": "Information"
  ```
  This shows you every SQL statement EF runs.

✅ **Done when:** the app starts and the database has 6 tables (5 plus the join table).

---

## Level 1: Dependency injection drills (no database)

These isolate DI so you understand it before the database is involved.

- [x] **1.1** Create `IClock` with a `DateTime UtcNow { get; }` property and a `SystemClock` class that implements it. Register it, inject it into a `GET /time` endpoint and return the time.
- [x] **1.2** Create `IGreetingService` with two implementations, `EnglishGreeting` and `ArabicGreeting`. Register one, test it, then switch to the other by changing **only the registration line**. That's the point of interfaces.
- [x] **1.3** **Lifetime experiment.** Create an `OperationIdService` that generates a `Guid` in its constructor.
  - Register it 3 ways under 3 interfaces: `ISingletonOp`, `IScopedOp`, `ITransientOp`.
  - In one endpoint, inject **each one twice** and also a helper service that injects them too. Return all the Guids.
  - Call the endpoint twice and explain in your own words why some Guids match and others don't.
- [x] **1.4** **Service depending on a service.** Create `IDueDateCalculator`, which injects `IClock` and returns `UtcNow + 14 days`. Notice you never wrote `new` for either one.
- [x] **1.5** **Break it on purpose.** Register `IDueDateCalculator` as **Singleton** and `IClock` as **Scoped**. Run the app and read the error. Fix it, and write down the rule in one sentence.
- [x] **1.6** **Options pattern.** In `appsettings.json` add `"LibrarySettings": { "LoanDays": 14, "MaxLoansPerMember": 3 }`. Create a `LibrarySettings` class, bind it with `builder.Services.Configure<LibrarySettings>(...)`, and inject `IOptions<LibrarySettings>` into the calculator in place of the hard-coded 14.
- [x] **1.7** **Extension method.** Move all of your registrations into `public static IServiceCollection AddLibraryServices(this IServiceCollection services)`, the way the Orders project does with `AddInfrastructure`. `Program.cs` should then have one line for them.

✅ **Done when:** you can explain Singleton, Scoped and Transient without notes.

---

## Level 2: INSERT (sending data to the database)

Always accept a **request DTO** (a `record`) and never the entity directly. Return a **response DTO**.

- [ ] **2.1** `POST /authors`. Accept `CreateAuthorRequest`, map it to `Author`, then `Add` + `SaveChangesAsync`. Return `201 Created` with the new Id. Check that the Id was filled in after saving.
- [ ] **2.2** `POST /genres`. Same as 2.1, but this time do it **without looking at 2.1**.
- [ ] **2.3** `POST /members`. Set `JoinedAtUtc` from your injected `IClock`, not from the request.
- [ ] **2.4** `POST /books` with an `AuthorId`. If the author doesn't exist, return `400`. Check first with `AnyAsync`.
- [ ] **2.5** `POST /books` with a list of `GenreIds`. Load those genres and attach them to `book.Genres`. Check the join table afterwards.
- [ ] **2.6** **Duplicates.** Post the same ISBN twice. Read the exception and find its type. Then handle it in two ways:
  - (a) check first with `AnyAsync`
  - (b) catch `DbUpdateException`

  Think about which one is safe when two requests arrive at the same moment.
- [ ] **2.7** **Seed endpoint.** `POST /dev/seed` uses `AddRange` to insert 10 authors, 6 genres, 40 books, 15 members and 60 loans, some returned, some overdue and some active. Use a single `SaveChangesAsync`. You need this data for everything below.
- [ ] **2.8** **Business rules in the database.** Move `LoanDays` and `MaxLoansPerMember` out of `appsettings.json` into a table, so you can change them while the app runs, without a deploy or a restart.
  - Create a `LibraryRules` entity with `Id`, `LoanDays` and `MaxLoansPerMember`. The table has **one row**. Add a migration and insert the default row (14 and 3). Look up `HasData` for seeding it in the migration.
  - `GET /admin/rules` returns the current rules. `PUT /admin/rules` changes them: load the row, change it, `SaveChangesAsync`. Validate the input: `LoanDays` must be greater than 0.
  - Change `DueDateCalculator` to read `LoanDays` from the database. It now needs `AppDbContext`, which is Scoped. Which lifetimes can the calculator have now? (Remember 1.5.)
  - Reading from the database is async, so the method has to change to `Task<DateTime> GetDueDateUtcAsync()`, in the interface too. Notice how async spreads to every caller.
  - Change `LoanDays` with `PUT`, then call `/due-date` and check that the result changed with no restart.
  - Think: every loan now runs an extra query to read the rules. Is that a problem? (Bonus: look up `IMemoryCache`.)

---

## Level 3: SELECT basics (getting data from the database)

Use `AsNoTracking()` on every read in this level, and return DTOs with `Select`.

**By id / single row**
- [ ] **3.1** `GET /authors/{id}`. Return `404` if it's missing (`FirstOrDefaultAsync`).
- [ ] **3.2** `GET /books/{id}`. Same as 3.1, but use `FindAsync`. What's the difference?
- [ ] **3.3** `GET /members/by-email/{email}` using `SingleOrDefaultAsync`. Why `Single` here?

**Filtering (WHERE)**
- [ ] **3.4** Books published after a year: `GET /books?minYear=2000`
- [ ] **3.5** Books under a price that are available (`AvailableCopies > 0`). This uses 2 conditions.
- [ ] **3.6** Authors from a list of countries: `?countries=Jordan,Egypt`. In SQL this is `IN`; in LINQ it's `.Contains`.
- [ ] **3.7** Search titles case-insensitively: `?search=harry`. Try `Contains`, then `EF.Functions.ILike`. Compare the generated SQL for the two.
- [ ] **3.8** **Optional filters.** One `GET /books` endpoint accepts `minYear`, `maxPrice`, `authorId` and `search`, all optional. Build the query step by step: `if (x is not null) query = query.Where(...)`. **This is the most common real-world pattern.**

**Sorting and paging**
- [ ] **3.9** Sort books by price descending, then by title.
- [ ] **3.10** `?sortBy=title|price|year&desc=true`
- [ ] **3.11** Paging: `?page=2&pageSize=10` with `Skip`/`Take`. Return `{ items, totalCount, page, pageSize }`. This needs two queries.

**Existence and counts**
- [ ] **3.12** `GET /members/{id}/has-overdue` returns a bool (`AnyAsync`).
- [ ] **3.13** `GET /stats/counts` returns the number of books, authors and active loans (`CountAsync` ×3).

---

## Level 4: Relationships and JOINs

- [ ] **4.1** `GET /books/{id}` with the author's name. Do it **twice**:
  - (a) with `Include`
  - (b) with `Select(b => new { b.Title, AuthorName = b.Author.Name })`

  Compare the SQL. Which one fetches less data?
- [ ] **4.2** `GET /authors/{id}` with all of their books listed.
- [ ] **4.3** `GET /books/{id}` with its genre names (many-to-many).
- [ ] **4.4** `GET /members/{id}/loans` with each loan's book title and author name. That's two levels deep: try both `ThenInclude` and projection.
- [ ] **4.5** **Filter by related data:** all books in the genre "Fantasy".
- [ ] **4.6** All authors who have **at least one** book in "Fantasy" (`Any` inside `Where`).
- [ ] **4.7** **LEFT JOIN idea:** authors with **zero** books.
- [ ] **4.8** Members who have **never** borrowed anything.
- [ ] **4.9** **Overdue report:** active loans where `DueAtUtc < now`, with member email, book title and days overdue.
- [ ] **4.10** Write 4.9 as **raw SQL** with `context.Database.SqlQuery<OverdueDto>($"...")`. Use the interpolated version, never string concatenation, and know why: concatenating values into SQL allows SQL injection.

---

## Level 5: Aggregates and GROUP BY

Write the SQL by hand first for every task in this level.

- [ ] **5.1** Average book price, cheapest book and most expensive book (`AverageAsync`, `MinAsync`, `MaxAsync`).
- [ ] **5.2** Total value of the inventory: `Sum(Price * TotalCopies)`.
- [ ] **5.3** Number of books per author: `GroupBy` → `Select(g => new { g.Key, Count = g.Count() })`.
- [ ] **5.4** Number of books per genre (via many-to-many).
- [ ] **5.5** Top 5 most-borrowed books of all time.
- [ ] **5.6** Top 3 members by number of loans this year.
- [ ] **5.7** Authors with more than 3 books. That's `HAVING` in SQL: a `Where` **after** the `GroupBy`.
- [ ] **5.8** Loans per month for the last 12 months.
- [ ] **5.9** Average price per genre, sorted from highest.

---

## Level 6: UPDATE and DELETE

- [ ] **6.1** `PUT /authors/{id}`. Load it tracked, change the properties, then `SaveChangesAsync`. Look at the SQL: does it update every column or only the ones that changed?
- [ ] **6.2** `PATCH /books/{id}/price` changes only the price.
- [ ] **6.3** The same as 6.2 with `ExecuteUpdateAsync`, without loading the entity. Compare the number of SQL statements.
- [ ] **6.4** `POST /books/raise-prices?genre=Fantasy&percent=10` raises prices for a whole group in one `ExecuteUpdateAsync`.
- [ ] **6.5** `PUT /books/{id}/genres` replaces a book's genre list. Load with `Include(Genres)`, clear the list, add the new ones and watch the join-table SQL.
- [ ] **6.6** `DELETE /genres/{id}` with `Remove`. Then delete an author who **has books**. What happens? Read about `OnDelete` (`Cascade`, `Restrict`) and choose deliberately.
- [ ] **6.7** `DELETE /loans/returned-before?date=...` deletes old history with `ExecuteDeleteAsync`. Return how many rows were deleted.
- [ ] **6.8** **Soft delete.** Add `IsDeleted` to `Member` and make `DELETE /members/{id}` set it instead of removing the row. Add a global query filter `HasQueryFilter(m => !m.IsDeleted)` and confirm that deleted members disappear from every query. Then find how to bypass the filter.

---

## Level 7: Business logic and transactions

- [ ] **7.1** `POST /loans` (borrow a book). In order:
  1. Check the member exists and isn't deleted.
  2. Check the book has `AvailableCopies > 0`.
  3. Check the member has fewer than `MaxLoansPerMember` active loans (from the rules table in 2.8).
  4. Create the loan, with `DueAtUtc` from `IDueDateCalculator`.
  5. Decrease `AvailableCopies`.

  Use **one** `SaveChangesAsync`. Explain why that's already atomic.
- [ ] **7.2** `POST /loans/{id}/return` sets `ReturnedAtUtc` and increases `AvailableCopies`. Returning the same loan twice must not increase the count twice.
- [ ] **7.3** Do 7.1 again using `ExecuteUpdateAsync` for the stock decrement. Now you **need** an explicit transaction. Use `BeginTransactionAsync`, the same pattern as `RefreshTokenService` in the Orders project.
- [ ] **7.4** **Race condition.** A book has 1 copy left and two people borrow it at the same time. Make the decrement conditional: `Where(b => b.Id == id && b.AvailableCopies > 0).ExecuteUpdateAsync(...)`. If 0 rows were affected, return `409 Conflict`.

---

## Level 8: Refactor into layers (DI again, at scale)

- [ ] **8.1** Move all database code out of the endpoints into `BookService`, `AuthorService`, `LoanService` and so on, each behind an interface. Endpoints only call services.
- [ ] **8.2** Split the solution into 4 projects, like the Orders app: `Library.Domain` (entities), `Library.Application` (interfaces, DTOs, services), `Library.Infrastructure` (DbContext, repositories) and `Library.Api`. Get the project references right: Api → Infrastructure → Application → Domain.
- [ ] **8.3** Each layer gets its own `AddXxx()` registration extension method.
- [ ] **8.4** **Test the swap:** write an `InMemoryAuthorRepository` that uses a `List<Author>`, register it in place of the EF one, and confirm the endpoints still work without changes.

---

## Level 9: Docker basics (only after Level 8)

Simple, everyday Docker only. The goal: run PostgreSQL and your API in containers, and understand what each command does. No Kubernetes, no cloud.

**Words to know first:** an **image** is a template (like a class). A **container** is a running copy of an image (like an object). A **Dockerfile** is the recipe that builds an image.

- [ ] **9.1** **First container.** Install Docker Desktop and run `docker run hello-world`. Then try `docker ps`, `docker ps -a` and `docker images`. Explain in your own words: what is the difference between an image and a container?
- [ ] **9.2** **PostgreSQL in a container.** Run the official `postgres` image with a name, a password (an environment variable) and a port mapping (`-p`). Point your connection string at it, apply your migrations, and call `POST /dev/seed`.
  - Practise `docker stop`, `docker start`, `docker logs` and `docker rm`.
  - What does `-p 5433:5432` mean? Which number is on your machine and which is inside the container?
- [ ] **9.3** **Volumes: keep your data.** Delete the Postgres container and create it again. Is your data still there? Now do it again with a **volume** (`-v`) and check that the data survives.
- [ ] **9.4** **Dockerfile for the API.** Write a `Dockerfile` that builds and runs `library`. Look up the official .NET example. It uses **two stages**: the `sdk` image to build and the smaller `aspnet` image to run. Why two stages? Also add a `.dockerignore` so `bin/` and `obj/` aren't copied.
- [ ] **9.5** **Run your API image.** `docker build -t library-api .`, then `docker run` it with a port mapping. Pass the connection string as an environment variable (look up how `ConnectionStrings__...` maps to `appsettings.json`).
  - It can't reach the database at `localhost`. Why? What does `localhost` mean **inside** a container?
- [ ] **9.6** **Docker Compose.** Write a `compose.yaml` with two services, `db` and `api`. Start everything with `docker compose up` and stop it with `docker compose down`.
  - The API connects to the database using the **service name** as the host, not `localhost`.
  - Use a named volume for the database data.
  - Never put real passwords in a file you commit. Use a `.env` file and add it to `.gitignore` (remember G.3).

✅ **Done when:** one `docker compose up` starts the database and the API, the endpoints work, and you can explain image vs container, port mapping, and volumes without notes.

---

## Order and pacing

- Levels 0–1 in the first session. Levels 3–5 are the core: **don't skip the "do it twice" tasks**, because the repetition is what makes it stick.
- Level 9 (Docker) comes last. Don't start it until Level 8 is done, so you learn one new thing at a time.
- If a task takes over 30 minutes, send your attempt and the error, and ask for a hint rather than the answer.
- Keep a `NOTES.md` in the project. After each level, write down 3 things you learned in your own words.
