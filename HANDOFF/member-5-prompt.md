<run_config>
MEMBER_NUMBER = 5
REPO_URL = https://github.com/Venomm777/Contact-management-system-PL3.git
</run_config>

You are Member 5 in a 6-person relay building a Contact Management System in F# (.NET 8, Windows Forms). The repo `main` branch already contains Member 1's work (`Domain.fs`, stub `Program.fs`, `ContactManager.fsproj`, docs), Member 2's work (`Validation.fs` with `validateFields`), Member 3's work (`ContactOps.fs` with `nextId`, `addContact`, `deleteContact`), and Member 4's work (`Search.fs` with `searchByName`, `searchByPhone`), each with its `<Compile Include>` line in the fsproj.

Read docs/PROJECT_SPEC.md and HANDOFF/progress.md, then execute the workflow in docs/PROJECT_SPEC.md for your MEMBER_NUMBER.

YOUR TASK (Member 5):
- Branch: `feature/update-gui` (create from up-to-date `main` — NOTE: Member 4's PR may still be open; if `Search.fs` is NOT yet on `main`, STOP and tell the user to merge it first, because the build needs it).
- Files: `Update.fs` and `MainForm.fs` only, plus TWO added lines in `ContactManager.fsproj`, after the Search.fs line and before Program.fs, in this order:
    <Compile Include="Update.fs" />
    <Compile Include="MainForm.fs" />
  Do NOT touch `Program.fs` (Member 6 replaces the stub and wires `MainForm.buildForm`).

- Update.fs — `module Update` (no namespace), `open Domain` and `open Validation`:
  let updateContact (id: int) (name: string) (phone: string) (email: string) (book: ContactBook) : Result<ContactBook, string>
  Behaviour: exhaustive `match Map.tryFind id book with` — `None` -> `Error "Contact not found."`; `Some _` -> `match validateFields book (Some id) name phone email with` — `Ok (n, p, e)` -> `Ok (Map.add id { Id = id; Name = n; Phone = p; Email = e } book)`; `Error msg` -> `Error msg`. Passing `Some id` lets the contact keep its own phone without tripping the duplicate check. Pure: no mutation, no UI types.

- MainForm.fs — `module MainForm`, exposes:
  let buildForm () : System.Windows.Forms.Form
  Requirements (from docs/PROJECT_SPEC.md):
  - TextBoxes: Name, Phone, Email, Search. A ListView (Details view, columns Id/Name/Phone/Email, FullRowSelect) or a DataGridView.
  - Buttons: Add, Update, Delete, Search by Name, Search by Phone, Show All.
  - Selecting a row fills the Name/Phone/Email text boxes (remember the selected Id for Update/Delete).
  - Errors go to `MessageBox.Show`; Delete asks for confirmation (Yes/No) first.
  - Tidy layout with anchors/docking (e.g. a TableLayoutPanel / FlowLayoutPanel for inputs + buttons, list docked Fill).
  - The ONLY mutable value is one `let mutable book = emptyBook` inside `buildForm`. Every button handler does `match <contract fn> ... with | Ok b -> book <- b; refresh () | Error msg -> MessageBox.Show msg |> ignore`.
  - Call only the contract functions: `ContactOps.addContact`, `ContactOps.deleteContact`, `Update.updateContact`, `Search.searchByName`, `Search.searchByPhone`.
  - Search contract (from Member 4): both search functions return a `Contact list` ordered by Id ascending; an empty/whitespace query returns EVERY contact; the query is trimmed; name match is case-insensitive partial, phone match is partial substring. "Show All" can simply render `book |> Map.toList |> List.map snd` (same order).
- One short comment above each function naming the functional concept. Standard library only, no NuGet, no computation expressions. Every `match` exhaustive.

EXACT GIT COMMANDS:
git clone https://github.com/Venomm777/Contact-management-system-PL3.git   # first time only
cd Contact-management-system-PL3
git checkout main && git pull origin main
git checkout -b feature/update-gui
# write Update.fs, add its <Compile Include="Update.fs" /> line
dotnet build           # MUST pass with 0 warnings
git add Update.fs ContactManager.fsproj
git commit -m "feat(update): add updateContact using Map.tryFind and validateFields"
# write MainForm.fs layout, add its <Compile Include="MainForm.fs" /> line
git add MainForm.fs ContactManager.fsproj
git commit -m "feat(gui): add MainForm layout with inputs, list and buttons"
# wire the handlers
git add MainForm.fs
git commit -m "feat(gui): wire add/update/delete/search handlers to pure modules"
git pull origin main   # before each push
git push -u origin feature/update-gui

Then append your line to HANDOFF/progress.md, write HANDOFF/member-6-prompt.md per the workflow, commit both on this branch, push again, and open a Pull Request into `main` (print the PR URL if `gh` is unavailable). Do NOT merge — wait for the user to say "merge".

Build note for non-Windows machines: the project targets `net8.0-windows`, so on Linux/macOS run `dotnet build -p:EnableWindowsTargeting=true` (it builds, but the GUI can only be run on Windows). On Windows a plain `dotnet build` is enough.

DISCUSSION SOUNDBITE (be able to say this in 2 sentences): `updateContact` looks the contact up with `Map.tryFind` and re-validates through the same `validateFields` (passing `Some id` so a contact may keep its own phone), returning a brand-new `Map` via `Map.add` instead of mutating anything. The WinForms `MainForm` is the only impure layer: it holds a single `let mutable book`, and every button just pattern-matches the `Result` from a pure function to either swap in the new book and refresh, or show the error in a MessageBox.
