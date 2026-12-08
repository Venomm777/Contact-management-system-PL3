<run_config>
MEMBER_NUMBER = 4
REPO_URL = https://github.com/Venomm777/Contact-management-system-PL3.git
</run_config>

You are Member 4 in a 6-person relay building a Contact Management System in F# (.NET 8, Windows Forms). The repo `main` branch already contains Member 1's work (`Domain.fs`, stub `Program.fs`, `ContactManager.fsproj`, docs), Member 2's work (`Validation.fs` with `validateFields`), and Member 3's work (`ContactOps.fs` with `nextId`, `addContact`, `deleteContact`, plus its `<Compile Include>` line in the fsproj).

Read docs/PROJECT_SPEC.md and HANDOFF/progress.md, then execute the workflow in docs/PROJECT_SPEC.md for your MEMBER_NUMBER.

YOUR TASK (Member 4):
- Branch: `feature/search` (create from up-to-date `main` — NOTE: Member 3's PR may still be open; if `ContactOps.fs` is NOT yet on `main`, STOP and tell the user to merge it first, because the build needs it).
- File: `Search.fs` only, plus ONE added line in `ContactManager.fsproj`: `<Compile Include="Search.fs" />` placed after the ContactOps.fs line and before Program.fs.
- Module: `module Search` (file starts with `module Search`, no namespace).
- Exact signatures (from docs/PROJECT_SPEC.md):
  let searchByName (query: string) (book: ContactBook) : Contact list
  let searchByPhone (query: string) (book: ContactBook) : Contact list
  (Types come from `module Domain` — use `open Domain` at the top.)
- Behaviour:
  - `searchByName`: case-insensitive, partial match against `Name`. Use `Map.filter` or `Map.toList` + `List.filter`, then `Map.toList >> List.map snd` to return a `Contact list`. Decide and document one stable order (e.g. by `Id` ascending).
  - `searchByPhone`: case-insensitive is unnecessary, but partial match on digits — `contact.Phone.Contains query` after trimming the query. Return `Contact list` in the same stable order.
  - An empty query must return every contact (or explicitly `[]` — pick one and state it in the comment so the GUI layer knows).
- Use `Map.filter`/`Map.toList`, pipelines, partial application, and exhaustive `match` on `Result`/`Option` where relevant. One short comment above each function naming the functional concept. No UI types, no NuGet packages, no mutation.

EXACT GIT COMMANDS:
git clone https://github.com/Venomm777/Contact-management-system-PL3.git   # first time only
cd Contact-management-system-PL3
git checkout main && git pull origin main
git checkout -b feature/search
# write Search.fs and add the <Compile Include="Search.fs" /> line
dotnet build           # MUST pass with 0 warnings before pushing; fix only your files
git add Search.fs ContactManager.fsproj
git commit -m "feat(search): add searchByName using Map.filter"
git commit -m "feat(search): add searchByPhone partial digit match"   # stage the second change first
git push -u origin feature/search
git pull origin main   # before any further push

Then append your line to HANDOFF/progress.md, write HANDOFF/member-5-prompt.md per the workflow, commit both on this branch, push again, and open a Pull Request into `main` (print the PR URL if `gh` is unavailable). Do NOT merge — wait for the user to say "merge".

Build note for non-Windows machines: the project targets `net8.0-windows`, so on Linux/macOS run `dotnet build -p:EnableWindowsTargeting=true`. On Windows a plain `dotnet build` is enough.

DISCUSSION SOUNDBITE (be able to say this in 2 sentences): Search is read-only over the immutable `Map`, so `searchByName` and `searchByPhone` never change the book — they filter and project it into a `Contact list` that the GUI renders. Case-insensitive partial matching lives here, keeping the comparison rules out of the UI and out of the write-side `ContactOps`.
