# Sort Review API

A small ASP.NET Core Web API that sits next to the Python/YOLO waste-sorter and closes a loop the Python side leaves manual: every time the local model isn't confident and Claude's vision fallback has to answer instead, that event gets appended to `logs/fallback_log.csv` (see `waste_sorter/fallback_logger.py`). The main README says to "periodically review" that file by hand and use the worst misses to decide what to retrain next. This API turns that into an actual reviewable queue — import the CSV, correct the wrong guesses, export the corrected, reviewed rows as the next batch of training data.

It does **not** replace `rules.yaml` as the source of truth for bin rules — it only reads it (`GET /api/rules`), the same as `waste_sorter/rules_engine.py` does. There's deliberately no write endpoint for rules: that file is still meant to be hand-edited.

## Why this, and not a rules-CRUD API

The original idea for this stretch project was a "Bin Rules API" — full CRUD over `rules.yaml` in its own SQLite store. That would create a second, competing source of truth for the exact thing `rules.yaml`'s own header comment calls out as *the* single editable source of truth. The review queue was the actual gap in this project (no tooling exists for it today), so it's what this API does instead. Rules stay read-only here.

## Architecture

```
logs/fallback_log.csv  ──import──▶  SortRecords (SQLite)  ──review──▶  export (corrected CSV)
                                           ▲
rules.yaml  ──read-only──▶  GET /api/rules ┘  (same file waste_sorter/rules_engine.py reads)
```

- **Controllers** — thin: parse input, call a service/DbContext, map to a DTO, return a status code.
- **Services** — `IRulesRepository` (reads `rules.yaml` via YamlDotNet, no cache, no write path) and `IFallbackLogImporter` (reads the CSV via CsvHelper, dedupes against the DB, inserts new rows).
- **Data** — EF Core + SQLite. `SortRecord` is the one entity. Migrations live in `src/SortReviewApi/Data/Migrations`.
- **Middleware** — `GlobalExceptionHandler` (the .NET 8+ `IExceptionHandler` pattern) catches anything a controller didn't handle and returns `ProblemDetails` instead of a raw 500.
- **DTOs** — controllers never return the EF entity directly; `SortRecordDto`, `RuleDto`, etc. are the actual wire contracts, with DataAnnotations validation on request DTOs (`ReviewSortRecordRequest`).

## Endpoints

| Method | Route | What it does |
|---|---|---|
| `GET` | `/api/rules` | All categories from `rules.yaml` — `{ category, bin, steps }` |
| `GET` | `/api/rules/{category}` | One category's rule, 404 if unknown |
| `GET` | `/api/rules/confidence-threshold` | The confidence threshold `rules.yaml` currently sets |
| `POST` | `/api/sort-records/import` | Reads `logs/fallback_log.csv`, inserts rows not already imported (deduped on timestamp + image id) |
| `GET` | `/api/sort-records?reviewed=&isNewCategory=&bin=&category=&page=&pageSize=` | Paged, filterable list, newest first |
| `GET` | `/api/sort-records/{id}` | One record, 404 if missing |
| `POST` | `/api/sort-records/{id}/review` | Body `{ correctedCategory, reviewedBy? }` — marks it reviewed |
| `GET` | `/api/sort-records/export?reviewedOnly=true` | CSV of (by default, only reviewed) records with their corrected category — ready to feed back into retraining |

Swagger UI is at `/swagger` when running in Development.

## Running it

Requires the .NET SDK (this was built against .NET 11; .NET 9+ will also work — adjust `<TargetFramework>` in `SortReviewApi.csproj` if you're on an earlier LTS).

```bash
cd api
dotnet tool restore          # installs dotnet-ef (pinned in dotnet-tools.json)
dotnet build

cd src/SortReviewApi
dotnet run
```

The database (`sortreview.db`, SQLite) is created and migrated automatically on startup — there's no separate setup step. By default the API reads/writes relative to the main project's `rules.yaml` and `logs/fallback_log.csv` (see `RepoPaths` in `appsettings.json`); override those in `appsettings.Development.json` or an environment variable if your checkout is laid out differently.

Try it once it's running:

```bash
curl http://localhost:5009/api/rules
curl -X POST http://localhost:5009/api/sort-records/import
curl http://localhost:5009/api/sort-records
```

(Port is set in `Properties/launchSettings.json`; the console output on startup confirms it.)

## Testing

```bash
cd api
dotnet test
```

11 xUnit tests, using `WebApplicationFactory<Program>` for real HTTP-level integration tests. Each test gets its own temp SQLite file and its own small fixture `rules.yaml`/`fallback_log.csv` (see `tests/SortReviewApi.Tests/TestFixtures.cs` and `CustomWebApplicationFactory.cs`) — no test touches the real project files, and tests don't share state with each other.

## What this is meant to demonstrate

Dependency injection and service lifetimes, EF Core (migrations, LINQ, a value converter to work around a real SQLite/`DateTimeOffset` ordering limitation — see the comment in `Data/SortReviewDbContext.cs`), DTOs and request validation, the exception-handling middleware pipeline, REST conventions (status codes, paging, filtering), and integration testing with `WebApplicationFactory`.

## Possible next steps

Not built here, on purpose, to keep scope realistic — but natural extensions if you want to keep going:

- **JWT auth** — scope sort records per user instead of one shared queue.
- **`IClassifier` + a live `/api/sort`** — a `FakeClassifier` for local dev, and a `PythonClassifier` that calls a small FastAPI wrapper around the YOLO model over HTTP, so a photo could go in one end and a bin + prep steps come out the other, with low-confidence results landing straight in the review queue instead of needing a separate CSV import.
- **Dockerfile** — containerize for deployment.
