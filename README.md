# Xperience by Kentico Projects

Three ASP.NET Core sites built on Xperience by Kentico.

| Project | Solution | Database |
|---|---|---|
| `UniNews CMS` | `MyProject.slnx` | `MyProjectDb` |
| `HomeService CMS` | `HomePro.sln` | `HomePro` |
| `EdukateProject` | `Edukate.sln` | `EdukateDb` |

## Running a project

```
cd "<project folder>"
dotnet tool restore
dotnet run
```

Admin UI is at `/admin`. Each project uses a LocalDB connection string
(`(localdb)\MSSQLLocalDB`) defined in its `appsettings.json`; restore or create the
matching database before the first run.

Build output (`bin/`, `obj/`, `.vs/`) is not tracked.
