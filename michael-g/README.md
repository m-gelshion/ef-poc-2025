# EDI 837P Ingestion

A .NET 10 console application that reads an X12 837P (professional claim) file with EdiFabric, validates it, and stores it in SQL Server Express using Entity Framework Core.

## Prerequisites

- .NET 10 SDK
- SQL Server Express
- An EdiFabric license key (a trial key works). See [EdiFabric licensing](https://www.edifabric.com/docs/edifabric-net/licensing.html) for how to get one
- EF Core CLI tools: `dotnet tool install --global dotnet-ef --version "10.*"`

## Setup

Start in the `michael-g/` folder unless a step changes folders. The examples use PowerShell.

1. Restore and build:

   ```powershell
   dotnet restore EDI837.slnx
   dotnet build EDI837.slnx
   ```

2. Set the connection string. Create an `appsettings.json` file in both `src/EDI837.ConsoleApp` (used to run the app) and `src/EDI837.Data.Sql.EfCore` (used by migrations). Adjust the server name to match your instance.

   ```json
   {
     "ConnectionStrings": {
       "HIPAA_5010": "Server=.\\SQLEXPRESS;Database=Hipaa5010;Trusted_Connection=True;TrustServerCertificate=True"
     }
   }
   ```

   You can copy `appsettings.Development.example.json` in each of those folders and rename the copy to `appsettings.json`. The `appsettings.json` files are excluded by `.gitignore`, so each developer creates their own. A `ConnectionStrings__HIPAA_5010` environment variable also works and overrides the file.

3. Set the license key (skip if it's already in `.env`):

   ```powershell
   $env:EDIFABRIC_KEY = "<your-key>"
   ```

4. Create the database from the migrations:

   ```powershell
   cd src/EDI837.Data.Sql.EfCore
   dotnet ef database update
   cd ../..
   ```

## Run

Run from the console project folder so that `appsettings.json` is found:

```powershell
cd src/EDI837.ConsoleApp
dotnet run -- --input ../../samples/837P.edi
```

The application prints a summary for each transaction: its ID, whether it is a duplicate, the number of claims added, and any duplicate patient control numbers.

## Configuration

| Setting | Source | Required | Default |
|---|---|---|---|
| Input file | `--input <path>` | Yes | none |
| License key | `EDIFABRIC_KEY` (environment or `.env`), or `--edifabric-key <key>` to override | Yes | none |
| Database | `ConnectionStrings:HIPAA_5010` in `appsettings.json`, or `ConnectionStrings__HIPAA_5010` | Yes | none |
| License cache refresh (minutes) | `CACHE_REFRESH_RATE_MINUTES` | No | 3600 |

### License key

Set `EDIFABRIC_KEY` once, either as an environment variable or in `src/EDI837.ConsoleApp/.env` (copy `.env.sample` and add your key).

Pass `--edifabric-key` only if no stored value exists, or to override it for one run:

```powershell
dotnet run -- --input ../../samples/837P.edi --edifabric-key "<your-key>"
```

Do not commit keys, `.env` files or connection strings.

## Tests

From the `michael-g/` folder:

```powershell
dotnet test tests/EDI837.Tests/EDI837.Services.Tests.csproj
```

The NUnit tests cover a missing file, a successful parse and mapping, and missing or invalid license keys. They mock the repository, so no database is needed.

## Architecture

See [docs/architecture.md](docs/architecture.md) for project responsibilities, the ingestion flow, database design and duplicate handling.

## Data sensitivity

837 files carry protected health information, and this application stores the raw file and claim details unencrypted by its own code. Use test data only unless the database is secured appropriately.

## Scope

Only 837P is processed. S3 ingestion (Phase 2) and configurable SNIP validation levels (Phase 3) are not implemented.
