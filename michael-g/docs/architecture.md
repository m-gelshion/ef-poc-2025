# Architecture

The application ingests an X12 837P file, validates each transaction and stores it in SQL Server.

## Projects

```mermaid
graph TD
    ConsoleApp --> Services
    ConsoleApp --> Common
    Services --> Repositories[Data.Repositories]
    Services --> Common
    Repositories --> EfCore[Data.Sql.EfCore]
    Repositories --> Common
```

| Project | Responsibility |
|---|---|
| `EDI837.ConsoleApp` | Startup, configuration, console output |
| `EDI837.Services` | Ingestion workflow, EdiFabric access, 837P mapper |
| `EDI837.Common` | Models, interfaces, `Result` |
| `EDI837.Data.Repositories` | Persistence and duplicate detection |
| `EDI837.Data.Sql.EfCore` | DbContext, entities, migrations |

## Ingestion flow

1. `App` loads the EdiFabric license and checks the input file.
2. `Edi837IngestionService` reads the file once and parses it in memory with `X12Reader`.
3. Each 837P transaction is validated.
4. `TS837PMapper` maps it to the domain model, for both subscriber and dependent patients.
5. `Edi837Repository` removes duplicates and saves the transaction with its claims.
6. `App` prints a summary for each transaction.

## Patterns

- Each layer registers its services through a `DependencyInjection` extension method.
- `App` is resolved from a service scope, so the DbContext is scoped to the run.
- Services return `Result` or `Result<T>` to report success or failure.
- `IFileSystem` allows file access to be mocked in tests.

## Database

| Table | Contents |
|---|---|
| `Edi837Transaction` | Envelope identifiers, BHT data, file name, raw X12 content |
| `Edi837Claim` | Key claim fields and the parsed claim as JSON |

A transaction has many claims. Deleting a transaction deletes its claims.

### Duplicate handling

| Record | Unique on |
|---|---|
| Transaction | Sender ID, receiver ID, ISA control number, ST control number, BHT03 |
| Claim | Billing NPI, patient control number, statement-from date, claim frequency code |

A duplicate transaction is not saved again. In a new transaction, duplicate claims are skipped and reported.

## Design decisions

- Raw X12 is kept for traceability, and claim JSON keeps details that have no column of their own.
- Duplicate rules are checked in code and backed by unique indexes.

## Limitations

- Only 837P is processed.
- Each transaction is saved separately, so a later failure leaves earlier ones saved.
- A claim with no line service date gets the minimum date as its statement-from date.
- Raw content and claim JSON can contain protected health information and are not encrypted by the application.

## Next steps

- Phase 2: read files from S3 (mocked with moto) and process them asynchronously.
- Phase 3: add configurable SNIP validation levels.
