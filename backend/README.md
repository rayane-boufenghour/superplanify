# SuperPlanify backend

This folder contains the SuperPlanify ASP.NET Core solution.

## Setup

### Get dependencies

After cloning the repository, go to the .slnx's directory and make sure all dependencies are available and try to build the solution.

```
dotnet restore
dotnet tool restore
dotnet build
```

### Set up development secrets

From the .csproj directory, type :
```
dotnet user-secrets init
 dotnet user-secrets set "ConnectionStrings:SuperPlanify" "Host=localhost;Port=5432;Database=superplanify_dev;Username=superplanify;Password=superplanify_dev_password"                           
```

This is only for development environment. Make sure you use the secrets you use in your own environment.

### Troubleshooting

This command shows useful information about DbContext.

```
dotnet ef dbcontext info
```

Output example :

```
Build started...
Build succeeded.
Type: SuperPlanify.Api.Persistence.SuperPlanifyDbContext
Provider name: Npgsql.EntityFrameworkCore.PostgreSQL
Database name: superplanify_dev
Data source: tcp://localhost:5432
Options: None
```
