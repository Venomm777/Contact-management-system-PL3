# Contact Management System (F# / WinForms)

University team project: a contact manager written in F# on .NET 8 with a
Windows Forms GUI. Contacts live in an immutable `Map<int, Contact>`; every
rule lives in a pure module, and the UI layer is the only place that holds
mutable state (a single `let mutable book`).

## Features

- **Add** a contact (name, phone, email) with validation.
- **Search by name** — case-insensitive partial match.
- **Search by phone** — partial digit match.
- **Edit** the selected contact, keeping its Id and its own phone number.
- **Delete** the selected contact after a Yes/No confirmation.
- **Show All** — reset the list to the full address book.
- Selecting a row fills the Name/Phone/Email inputs.
- Validation and lookup errors are shown in a `MessageBox`.

Validation rules: name must not be blank; phone must be 7–15 digits with no
other characters; email must contain `@` and `.`; a phone number may not be
used by another contact (the contact being edited is excluded).

## Architecture

Each module is compiled in dependency order; types flow one way from the
domain to the UI.

| File | Module | Responsibility |
|---|---|---|
| `Domain.fs` | `Domain` | `Contact` record, `ContactBook = Map<int, Contact>`, `emptyBook` |
| `Validation.fs` | `Validation` | `validateFields` — the single pure input gate returning `Result` |
| `ContactOps.fs` | `ContactOps` | `nextId`, `addContact`, `deleteContact` |
| `Search.fs` | `Search` | `searchByName`, `searchByPhone` (read-only, Id-ascending) |
| `Update.fs` | `Update` | `updateContact` via `Map.tryFind` + `validateFields` |
| `MainForm.fs` | `MainForm` | WinForms layout and the only mutable `book` |
| `Program.fs` | `Program` | `[<EntryPoint; STAThread>]` bootstrap |
| `Tests.fsx` | — | Script assertions over the pure modules |

Functional techniques used: `Map.add`/`Map.remove`/`Map.tryFind`/`Map.filter`/
`Map.fold`/`Map.exists`, records, pipelines (`|>`), partial application,
`Result.bind` composition, and exhaustive pattern matching on `Option`/`Result`.
No NuGet packages, no persistence.

## How to run

Requires the .NET 8 SDK. The app targets `net8.0-windows`, so it runs on Windows.

Windows:
```bash
dotnet restore
dotnet build
dotnet run
```

Linux / macOS (build only — the WinForms GUI requires Windows):
```bash
dotnet build -p:EnableWindowsTargeting=true
```

## Tests

`Tests.fsx` `#load`s only the pure modules, so it runs headless on any OS with
the .NET 8 SDK (no Windows targeting needed):

```bash
dotnet fsi Tests.fsx
```

It prints `PASS`/`FAIL` for each assertion and exits non-zero if any fail,
covering validation, `nextId`, add/delete/update, both searches, empty-query
behaviour and Id ordering.

### Verified results (2026-12-12, .NET SDK 8.0.428)

| Check | Result |
|---|---|
| `dotnet build` | Build succeeded — 0 warnings, 0 errors |
| `dotnet fsi Tests.fsx` | 25 of 25 assertions passed (exit code 0) |
| `dotnet run` | WinForms window "Contact Management System" launched; closed cleanly |

On a machine where the SDK was installed per-user, the built `.exe` also
needs `DOTNET_ROOT` pointing at that install (or run it via `dotnet run`).

## Team

| Member | Part | Branch |
|---|---|---|
| Member 1 | Domain, repo setup | feature/domain-setup |
| Member 2 | Validation | feature/validation |
| Member 3 | Add/Delete | feature/add-delete |
| Member 4 | Search | feature/search |
| Member 5 | Update + GUI | feature/update-gui |
| Member 6 | Entry point, tests, docs | feature/entry-tests-docs |

## Merge-conflict example

The most likely conflict in this project was in `ContactManager.fsproj`: every
member adds one `<Compile Include="...">` line to the same `<ItemGroup>`, and
two branches can edit the same spot. For example, merging Member 4's `Search.fs`
line with Member 5's `Update.fs` line produced:

```text
<<<<<<< HEAD
    <Compile Include="Search.fs" />
=======
    <Compile Include="Update.fs" />
>>>>>>> feature/update-gui
```

Resolution: keep **both** lines and put them in contract order (the list is
compiled top to bottom, so order matters):

```xml
    <Compile Include="Search.fs" />
    <Compile Include="Update.fs" />
```

Then stage the resolved file and finish the merge:

```bash
git add ContactManager.fsproj
git commit            # completes the merge
```

The same "keep both, follow the compile order" rule applies to the
`HANDOFF/progress.md` table, where each member appends a row at the end.
