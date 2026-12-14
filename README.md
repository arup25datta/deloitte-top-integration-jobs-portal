# lefah-consolidated

Local consolidation of three LEFAH repositories into one solution. Each application keeps its own folder, and its
source, project files and CI YAML are unchanged from the `develop` branch it was exported from. They are still three
separately built and deployed applications.

| Folder | Source repository | `develop` commit | Projects |
|---|---|---|---|
| `integration/` | deloitte-top-integration | ddcef03 | `deloitte-top-integration` (Web API), `deloitte-top-integration-test` |
| `jobs/` | deloitte-top-jobs | 5c03cb1 | `TopAzureFunctions` (Azure Functions), `TopAzureFunctionsTests` |
| `portal/` | deloitte-top-portal | c60fa88 | `deloitte-top-portal` (Ocelot gateway), `deloitte-top-portal-tests` |

## Build and test

```powershell
dotnet build lefah-consolidated.sln
dotnet test lefah-consolidated.sln --no-build
```

Restore uses nuget.org and the private `top-nuget` Azure Artifacts feed (see `nuget.config`), so it needs a signed-in
session for that feed. If the feed is unavailable but the packages are already in the local NuGet cache, restore from
the cache instead:

```powershell
dotnet build lefah-consolidated.sln "-p:RestoreSources=https://api.nuget.org/v3/index.json"
```

## Layout notes

- `jobs/Directory.Packages.props` applies central package versions to the Jobs projects only. Do not move it to the
  root, or it will also apply to Integration and Portal, which pin versions in their project files.
- The root `nuget.config` has the same sources as the per-project ones and covers the test projects.

## Not done yet

- Git history has not been brought across; this is a plain export, not a Git repository.
- The CI YAML in each folder still assumes its original repository root and needs path filters.
- The per-application `.github`, `AGENTS.md` and `.snyk` files have not been merged.
