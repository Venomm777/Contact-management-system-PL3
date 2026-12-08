# PROJECT_SPEC

The sections below are the authoritative spec for this project. Each member
follows `HANDOFF/progress.md` and this file.

## Context

Project: Contact Management System in F# (.NET 8) with a Windows Forms GUI. A university team of 6 builds it. Each member writes only their own files and pushes from their own GitHub account. The instructor grades the commit history, so every member's commits MUST come from that member's own git identity.

Technical rules:
- Contacts live in an immutable `Map<int, Contact>`; `Contact` is a Record.
- All logic outside `MainForm.fs` and `Program.fs` is pure: no mutation, no UI types.
- Use functional techniques: `Map.filter`, `Map.add`, `Map.remove`, `Map.tryFind`, `|>`, partial application, and pattern matching on `Option`/`Result`. Every `match` MUST be exhaustive.
- Standard library only (NO NuGet packages). No advanced abstractions (computation expressions, SRTP, type providers). No persistence, no extra features.
- Add one short comment above each function naming the functional concept it demonstrates.

## Shared contract

Compile order: Domain.fs → Validation.fs → ContactOps.fs → Search.fs → Update.fs → MainForm.fs → Program.fs

Domain.fs (module Domain):
  type Contact = { Id: int; Name: string; Phone: string; Email: string }
  type ContactBook = Map<int, Contact>
  let emptyBook : ContactBook = Map.empty

Validation.fs (module Validation):
  validateFields: ContactBook -> int option -> string -> string -> string -> Result<string * string * string, string>
  (args: book, id being edited (None when adding), name, phone, email. Rules: name not empty; phone digits only, 7–15 chars; email contains "@" and "."; phone must not duplicate another contact's phone, excluding the contact with the given id.)

ContactOps.fs (module ContactOps):
  nextId: ContactBook -> int
  addContact: string -> string -> string -> ContactBook -> Result<ContactBook, string>   (calls Validation.validateFields)
  deleteContact: int -> ContactBook -> Result<ContactBook, string>

Search.fs (module Search):
  searchByName: string -> ContactBook -> Contact list    (case-insensitive, partial match)
  searchByPhone: string -> ContactBook -> Contact list   (partial match on digits)

Update.fs (module Update):
  updateContact: int -> string -> string -> string -> ContactBook -> Result<ContactBook, string>   (uses Map.tryFind + Validation.validateFields)

MainForm.fs (module MainForm):
  buildForm: unit -> System.Windows.Forms.Form
  (TextBoxes: Name, Phone, Email, Search; a ListView or DataGridView; Buttons: Add, Update, Delete, Search by Name, Search by Phone, Show All. Selecting a row fills the text boxes. Errors go to MessageBox; delete asks for confirmation. Tidy layout with anchors/docking. The only mutable value is one `let mutable book`. Calls only the contract functions above.)

Program.fs (module Program):
  [<EntryPoint; STAThread>] main: runs Application.Run(MainForm.buildForm ())

ContactManager.fsproj: net8.0-windows, <UseWindowsForms>true</UseWindowsForms>, <OutputType>WinExe</OutputType>. Each member adds only their own `<Compile Include="...">` line, in compile order, before Program.fs.

## Member split

1. Domain + repo setup. Branch: feature/domain-setup. Files: Domain.fs, ContactManager.fsproj (Compile entries: Domain.fs and a stub Program.fs that only prints a placeholder line), .gitignore (bin/, obj/, .vs/), README.md skeleton, docs/PROJECT_SPEC.md.
2. Validation. Branch: feature/validation. File: Validation.fs.
3. Add + Delete. Branch: feature/add-delete. File: ContactOps.fs.
4. Search. Branch: feature/search. File: Search.fs.
5. Update + GUI. Branch: feature/update-gui. Files: Update.fs, MainForm.fs.
6. Entry point + tests + docs. Branch: feature/entry-tests-docs. Files: Program.fs (replace the stub), Tests.fsx (simple assertions over the pure functions), final README.md (description, how to run, team table, one documented merge-conflict example), then the final integration check.

## Workflow

Execute these steps in order for your MEMBER_NUMBER. Skip any file or step that already exists correctly (report "already done"), so re-running is safe.

1. Preflight. Run `git config user.name` and `git config user.email` and show them. STOP and ask for confirmation this is the identity of your member number before any commit. Clone REPO_URL if no local copy exists, otherwise `git checkout main` and `git pull`. If MEMBER_NUMBER > 1, verify the previous member's file exists on `main`; if it does not, STOP and tell the user.
2. Branch. Create and switch to this member's branch from the split table.
3. Build the part. Write only this member's files, following the shared contract exactly. Run `dotnet build`; it MUST succeed with no warnings before you push. Fix errors inside your own files only.
4. Commit. Make 3 to 5 small, meaningful commits using the conventional format, e.g. `feat(search): add searchByPhone using Map.filter`. Run `git pull origin main` before each push.
5. Push. Run `git push -u origin <branch>`. Show the push output.
6. Pull request. Open a Pull Request into `main` (use `gh pr create` if available, otherwise print the PR URL and the title/body to paste). Merge it only after the user says "merge".
7. Progress log. Append one line to HANDOFF/progress.md: member number, branch, files delivered, date, build status.
8. Handoff. Unless MEMBER_NUMBER = 6, write HANDOFF/member-<N+1>-prompt.md, a complete, self-contained, copy-paste prompt for the next member containing:
   - the <run_config> with MEMBER_NUMBER = N+1 and the same REPO_URL
   - one sentence on the repo state (which files are on `main`)
   - the line: "Read docs/PROJECT_SPEC.md and HANDOFF/progress.md, then execute the workflow in docs/PROJECT_SPEC.md for your MEMBER_NUMBER."
   - that member's exact task, branch name, and files from the split table
   - the exact git commands for that member
   - a two-sentence "discussion soundbite" explaining their part
   Commit this file on the current branch, so it reaches `main` with the PR.
9. If MEMBER_NUMBER = 6: do the integration check (`dotnet build`, `dotnet run`, run Tests.fsx), and print a checklist of Add, Search by Name, Search by Phone, Edit, Delete, Map/Record, functional techniques, WinForms UI, and the 6-member commit history (`git log --oneline --graph`), each with its file.
10. Report. Print a short summary: files created, commits made, push result, PR link, and the path of the next handoff prompt.

If MEMBER_NUMBER = 1, also write docs/PROJECT_SPEC.md containing, verbatim, the <context>, <shared_contract>, <member_split>, and <workflow> sections of the kickoff prompt, so later members can follow them.

## Constraints

- Touch only the files assigned to your member number. NEVER edit another member's file, rewrite git history, force-push, or commit directly to `main`.
- NEVER commit under an identity the user has not confirmed.
- State only what you verified. If a command or build fails, show the exact error and stop instead of guessing.
- Stop and ask before any destructive action, before any merge, and whenever the repo state differs from what the spec expects.
