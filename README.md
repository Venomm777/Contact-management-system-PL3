# Contact Management System (F# / WinForms)

University team project: a Windows Forms contact manager written in F#.
All business logic is pure and immutable; only the UI layer holds one mutable reference.

## Team
| Member | Part | Branch |
|---|---|---|
| Member 1 | Domain, repo setup | feature/domain-setup |
| Member 2 | Validation | feature/validation |
| Member 3 | Add/Delete | feature/add-delete |
| Member 4 | Search | feature/search |
| Member 5 | Update + GUI | feature/update-gui |
| Member 6 | Entry point, tests, docs | feature/entry-tests-docs |

## How to run
Requires the .NET 8 SDK.
```bash
dotnet restore
dotnet build
dotnet run
```

## Tests
```bash
dotnet fsi Tests.fsx
```
