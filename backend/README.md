# Backend — Development setup and EF Core migrations

## 1. Set up a fresh development environment

Requirements: .NET 10 SDK and the local PostgreSQL 17 environment (check the Docker Compose YAML configuration).

From `backend/`:

```sh
dotnet restore
dotnet tool restore
dotnet build
```

`dotnet restore` restores NuGet dependencies. `dotnet tool restore` restores local CLI tools, including `dotnet-ef`, from the committed tool manifest. No global EF Core tool installation is required.

For local HTTPS, trust the development certificate on the machine running the API:

```sh
dotnet dev-certs https --trust
```

## 2. Configure PostgreSQL

From the Docker Compose directory :

```sh
docker compose up -d
docker compose ps
```

Configure the Docker environment first, using its local environment configuration. Use an empty database for the first migration. If the intended development database does not already exist:

```sh
docker exec superplanify-postgres createdb -U superplanify superplanify_dev_v1
```

Run all subsequent .NET commands from `backend/SuperPlanify.Api/`, on the host running the API.

```sh
dotnet user-secrets set "ConnectionStrings:SuperPlanify" "Host=localhost;Port=5432;Database=superplanify_dev_v1;Username=superplanify;Password=YOUR_LOCAL_PASSWORD"
```

Adjust the database name and credentials to match the local environment. The committed `UserSecretsId` is reused after cloning; do not initialize it again. User Secrets are loaded in Development, stored locally outside Git, and are not encrypted. Never commit actual credentials or use User Secrets for production. Avoid exposing secrets in terminal history or logs.

```sh
dotnet ef --version
dotnet ef dbcontext info
dotnet ef database update
dotnet run --launch-profile https
```

Check the database name reported by `dbcontext info` before applying migrations.

## 3. Create and review a migration

After modifying entities or Fluent API configurations:

```sh
dotnet ef migrations has-pending-model-changes
dotnet ef migrations add MigrationName --output-dir Persistence/Migrations
dotnet ef migrations script PreviousMigration MigrationName --output migration.review.sql
```

Replace `PreviousMigration` and `MigrationName` with the actual migration names. Use `0` as the starting migration to generate SQL from an empty schema:

```sh
dotnet ef migrations script 0 --output schema.review.sql
```

Review `Up()`, `Down()` and the generated SQL before applying. Check column types, nullability, constraints, indexes, defaults, delete behaviors and potential data loss.

## 4. Apply and inspect migrations

```sh
dotnet ef dbcontext info
dotnet ef migrations list
dotnet ef database update
dotnet ef migrations has-pending-model-changes
```

`database update` applies pending migrations. Re-running it on an up-to-date database applies no additional migrations. `has-pending-model-changes` compares the current EF model with the migration snapshot, not with the live database schema.

To list migrations without connecting to PostgreSQL:

```sh
dotnet ef migrations list --no-connect
```

To inspect the development database :

```sh
docker exec -it superplanify-postgres psql -U superplanify -d superplanify_dev_v1
```

```sql
\dt -- show tables
\d+ events -- show a detailed view of the events table
\di -- show indexes
\dT+ -- show custom types/enums
SELECT * FROM "__EFMigrationsHistory"; -- show EF Core migration history
```

## 5. Roll back or remove a local migration

To remove the latest migration **if it has not been applied**:

```sh
dotnet ef migrations remove
```

EF Core checks the target database before removing the migration. If PostgreSQL is unavailable, EF Core 10 supports:

```sh
dotnet ef migrations remove --force
```

**Warning:** `--force` may also roll back an applied migration if the database is reachable. Use it only when the migration is known to be unapplied everywhere; otherwise prefer an explicit rollback against a verified local database.

To roll back an applied local migration to the previous one, then remove its files:

```sh
dotnet ef dbcontext info
dotnet ef database update PreviousMigration
dotnet ef migrations remove
```

To roll back all migrations on a disposable local database:

```sh
dotnet ef database update 0
```

**Warning:** rollback can delete tables or data. Check the target database first. Rolling back does not remove migration files, and does not restore lost data. Never remove or rewrite migrations already applied to shared or production databases; create a corrective migration instead.

## 6. Versioning rules

- Commit entities, configurations, migration files (including `.Designer.cs`), the model snapshot, project files and the local tool manifest.
- Do not commit credentials, `bin/`, `obj/` or temporary SQL review exports.
- EF Core migrations are the executable history of the application schema. Do not independently evolve the legacy handwritten SQL or modify the database schema manually.
- Use the DBML and architecture documentation as design references; keep them consistent with intentional schema changes.

## 7. Using Clerk webhooks locally

See - [Clerk webhooks — Local development](clerk_webhooks.md)