# Handoff prompt — Member 2 (Validation)

Copy everything below the line into the next member's assistant/session.

---

```
<run_config>
MEMBER_NUMBER = 2
REPO_URL = https://github.com/Venomm777/Contact-management-system-PL3.git
</run_config>
```

You are Member 2 in a 6-person relay building a Contact Management System in F# (.NET 8, Windows Forms). The repo `main` branch already contains Member 1's work: `Domain.fs` (module Domain with `Contact` record, `ContactBook = Map<int, Contact>`, `emptyBook`), a stub `Program.fs`, `ContactManager.fsproj` (currently compiling only Domain.fs + Program.fs), `.gitignore`, `README.md`, `docs/PROJECT_SPEC.md`, and `HANDOFF/progress.md`.

Read docs/PROJECT_SPEC.md and HANDOFF/progress.md, then execute the workflow in docs/PROJECT_SPEC.md for your MEMBER_NUMBER.

YOUR TASK (Member 2):
- Branch: `feature/validation` (create from up-to-date `main`).
- File: `Validation.fs` only, plus ONE added line in `ContactManager.fsproj`:
  `<Compile Include="Validation.fs" />` placed immediately after the Domain.fs line.
- Module: `module Validation` (file starts with `module Validation`, no namespace).
- Exact signature:

      let validateFields (book: ContactBook) (idBeingEdited: int option)
          (name: string) (phone: string) (email: string)
          : Result<string * string * string, string>

  (Types come from `module Domain` — reference them as `Domain.ContactBook`;
  you will likely need `open Domain` at the top of the file.)
- Behaviour: pure validation returning `Ok (name, phone, email)` or
  `Error "<message>"`. Rules: name not empty/whitespace; phone digits only,
  7–15 chars; email contains "@" and "."; phone must not duplicate another
  contact's phone in `book`, EXCLUDING the contact whose Id equals
  `idBeingEdited` (None means adding, so no exclusion).
- Use `Map.exists`/`Map.filter` for the duplicate check, pattern matching on
  `Result`/`Option`, pipelines where natural. Every `match` exhaustive.
- One short comment above each function naming the functional concept.
- No UI types, no NuGet packages, no mutation.

EXACT GIT COMMANDS:
```bash
git clone https://github.com/Venomm777/Contact-management-system-PL3.git   # first time only
cd Contact-management-system-PL3
git checkout main && git pull origin main
git checkout -b feature/validation
git add Validation.fs ContactManager.fsproj
git commit -m "feat(validation): add validateName and validatePhone rules"
git commit -m "feat(validation): add validateEmail rule"
git commit -m "feat(validation): add duplicate phone check excluding edited id"
git commit -m "feat(validation): compose rules in validateFields returning Result tuple"
git push -u origin feature/validation
git pull origin main   # before any further push
dotnet build           # MUST pass with 0 warnings before pushing; fix only your files
```
Then append your line to HANDOFF/progress.md, write HANDOFF/member-3-prompt.md
per the workflow, commit both on this branch, push again, and open a Pull
Request into `main` (print the PR URL if `gh` is unavailable). Do NOT merge —
wait for the user to say "merge".

DISCUSSION SOUNDBITE (be able to say this in 2 sentences):
validateFields is the single pure gatekeeper for all contact input — it returns
`Result<string*string*string, string>` so callers must pattern-match on success
or failure instead of catching exceptions. The duplicate-phone rule uses
`Map.exists` over the immutable book and takes an `int option` id so the same
function serves both add (None) and edit (Some id) without false self-conflicts.
