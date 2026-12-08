<run_config>
MEMBER_NUMBER = 3
REPO_URL = https://github.com/Venomm777/Contact-management-system-PL3.git
</run_config>

You are Member 3 in a 6-person relay building a Contact Management System in F# (.NET 8, Windows Forms). The repo `main` branch already contains Member 1's work (`Domain.fs`, stub `Program.fs`, `ContactManager.fsproj`, docs) and Member 2's work (`Validation.fs` with `validateFields`, plus its `<Compile Include>` line in the fsproj).
Read docs/PROJECT_SPEC.md and HANDOFF/progress.md, then execute the workflow in docs/PROJECT_SPEC.md for your MEMBER_NUMBER.
YOUR TASK (Member 3):
- Branch: `feature/add-delete` (create from up-to-date `main` — NOTE: Member 2's PR may still be open; if Validation.fs is NOT yet on `main`, STOP and tell the user to merge it first, because ContactOps.fs depends on it).
- File: `ContactOps.fs` only, plus ONE added line in `ContactManager.fsproj`: `<Compile Include="ContactOps.fs" />` placed after the Validation.fs line and before Program.fs.
- Module: `module ContactOps` (file starts with `module ContactOps`, no namespace).
- Exact signatures (from docs/PROJECT_SPEC.md):
  let nextId (book: ContactBook) : int
  let addContact (name: string) (phone: string) (email: string) (book: ContactBook) : Result<ContactBook, string>
  let deleteContact (id: int) (book: ContactBook) : Result<ContactBook, string>
  (Types come from `module Domain` and validation from `module Validation` — use `open Domain` and `open Validation` at the top.)
- Behaviour:
  - `nextId`: smallest unused positive int key (e.g. `book |> Map.fold (fun acc id -> max acc (id + 1)) 1`, or find first gap — pick one and keep it pure).
  - `addContact`: build a `Contact` with `nextId book`, call `Validation.validateFields book None name phone email`, and on `Ok (n, p, e)` return `Ok (Map.add contact.Id contact book)`; on `Error msg` return `Error msg`.
  - `deleteContact`: if `Map.containsKey id book` then `Ok (Map.remove id book)` else `Error "Contact not found."` (use `Map.tryFind`/`Map.containsKey` and pattern matching).
- Use `Map.add`, `Map.remove`, `Map.tryFind`/`Map.containsKey`, pipelines, and exhaustive `match` on `Result`/`Option`. One short comment above each function naming the functional concept. No UI types, no NuGet packages, no mutation.
EXACT GIT COMMANDS:
git clone https://github.com/Venomm777/Contact-management-system-PL3.git   # first time only
cd Contact-management-system-PL3
git checkout main && git pull origin main
git checkout -b feature/add-delete
git add ContactOps.fs ContactManager.fsproj
git commit -m "feat(ops): add nextId using Map.fold"
git commit -m "feat(ops): add addContact composing Validation.validateFields"
git commit -m "feat(ops): add deleteContact using Map.remove"
git push -u origin feature/add-delete
git pull origin main   # before any further push
dotnet build           # MUST pass with 0 warnings before pushing; fix only your files
Then append your line to HANDOFF/progress.md, write HANDOFF/member-4-prompt.md per the workflow, commit both on this branch, push again, and open a Pull Request into `main` (print the PR URL if `gh` is unavailable). Do NOT merge — wait for the user to say "merge".
DISCUSSION SOUNDBITE (be able to say this in 2 sentences): ContactOps is the write-side boundary of the app — `addContact` and `deleteContact` never touch the book directly but return a NEW `ContactBook` inside a `Result`, so the GUI just pattern-matches and swaps its single `book` value. `addContact` delegates all field rules to `Validation.validateFields`, keeping every rule in one pure place.
