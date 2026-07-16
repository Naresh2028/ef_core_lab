# EF Core Lab — Library Management API

A running .NET 10 Web API built specifically to nail down EF Core fundamentals: **relationships and navigation properties, when to use which query method, DbContext setup, and migrations.**

Domain: **Author → Book → BookDetail / Genre** — chosen deliberately because it contains **all three relationship types** in one small, understandable domain:

| Relationship | Where |
|---|---|
| One-to-Many | `Author` → `Books` |
| One-to-One | `Book` → `BookDetail` |
| Many-to-Many | `Book` ↔ `Genre` |

## Stack
.NET 10 Web API · EF Core 10 · PostgreSQL · Docker · **Scalar** (API docs — .NET's newer built-in alternative to Swagger/Swashbuckle)

## Start here

1. **[`Docs/EFCore-CheatSheet.md`](./Docs/EFCore-CheatSheet.md)** — relationship configuration for all 3 types, plus a full "which query method when" table (`Find` vs `FirstOrDefault`, `Select` vs `Include`, etc.)
2. **[`Docs/Migrations-Guide.md`](./Docs/Migrations-Guide.md)** — step-by-step migration workflow, since this project uses `EnsureCreated()` for convenience but explains exactly how to switch to real Migrations
3. **`Data/AppDbContext.cs`** — every relationship is configured with an explanatory comment directly above it, explaining *why*, not just *what*
4. **`Controllers/BooksController.cs`** — the main "query method tour": `Where`, `Include`, `ThenInclude`, `OrderBy`, `Skip/Take`, `Any`, all in one file with comments on when each is the right choice

## Run it

```bash
docker compose up --build
```
API + Scalar docs at **http://localhost:5200/scalar/v1** — Scalar gives you a clean, testable UI for every endpoint, similar to Swagger but with a nicer interface (this is .NET's newer default direction, worth knowing since Swashbuckle/Swagger is what most existing tutorials still show).

Seed data (2 authors, 3 genres) is created automatically on startup.

## A learning exercise once you've read through the code

Try adding a `Publisher` entity with a **one-to-many** relationship to `Book` (a publisher publishes many books) — this is the same relationship type as `Author → Books`, so it's good repetition. Then try making `Book.Isbn` genuinely unique with `HasIndex(...).IsUnique()`, and watch what happens if you try to insert two books with the same ISBN.

## Watching the actual SQL EF Core generates

`appsettings.json` has EF Core's command logging turned on (`Microsoft.EntityFrameworkCore.Database.Command: Information`). Run `docker compose up` **without** `-d` (so you see live logs) and watch the console as you call different endpoints — you'll see the exact SQL each `Include()`, `Where()`, and `Select()` produces. This is the single best way to build real intuition for what each method actually does under the hood, rather than memorizing the cheat sheet table alone.

## Project structure

```
EFCoreLab/
├── Data/AppDbContext.cs          # heavily commented — start here
├── Models/
│   ├── Author.cs                  # one-to-many "one" side
│   ├── Book.cs                    # sits in the middle of all 3 relationship types
│   ├── BookDetail.cs              # one-to-one "dependent" side (shared PK)
│   └── Genre.cs                   # many-to-many other side
├── Controllers/
│   ├── AuthorsController.cs      # Find vs FirstOrDefault, Any
│   ├── BooksController.cs        # the full query-method tour
│   └── GenresController.cs       # many-to-many attach/detach
├── Docs/
│   ├── EFCore-CheatSheet.md      # THE reference doc
│   └── Migrations-Guide.md
└── docker-compose.yml
```
