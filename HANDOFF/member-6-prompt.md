<run_config>
MEMBER_NUMBER = 6
REPO_URL = https://github.com/Venomm777/Contact-management-system-PL3.git
</run_config>

You are Member 6 in a 6-person relay building a Contact Management System in F# (.NET 8, Windows Forms). At handoff time, `main` contains Members 1-4; Member 5's `Update.fs` and `MainForm.fs` are on `feature/update-gui` and must be merged before you start. If `MainForm.fs` is not on `main`, stop and ask the user to merge Member 5's PR first.

Read docs/PROJECT_SPEC.md and HANDOFF/progress.md, then execute the workflow in docs/PROJECT_SPEC.md for your MEMBER_NUMBER.

YOUR TASK (Member 6):
- Branch: `feature/entry-tests-docs` (create from up-to-date `main` after confirming Member 5's `MainForm.fs` is present).
- Files: `Program.fs` (replace the stub with an `[<EntryPoint; STAThread>]` entry point that runs `Application.Run(MainForm.buildForm ())`), `Tests.fsx` (simple assertions over the pure functions), and `README.md` (final project description, how to run, team table, and one documented merge-conflict example). Do not change other members' source files or `ContactManager.fsproj`.
- Run the integration checks: `dotnet build`, `dotnet run` (confirm the WinForms app launches, then close it), and `dotnet fsi Tests.fsx`.
- Print a checklist covering Add, Search by Name, Search by Phone, Edit, Delete, Map/Record, functional techniques, WinForms UI, and the 6-member commit history (`git log --oneline --graph`), with the relevant file for each item.

EXACT GIT COMMANDS:
git clone https://github.com/Venomm777/Contact-management-system-PL3.git   # first time only
cd Contact-management-system-PL3
git checkout main && git pull origin main
# Confirm MainForm.fs from Member 5 is on main before continuing.
git checkout -b feature/entry-tests-docs
# Replace Program.fs, write Tests.fsx, and finalize README.md.
dotnet build
dotnet fsi Tests.fsx
dotnet run
git add Program.fs Tests.fsx README.md
git commit -m "feat(app): wire entry point, tests, and final documentation"
git pull origin main
git push -u origin feature/entry-tests-docs

Open a Pull Request into `main` (use `gh pr create` if available; otherwise print the PR URL and title/body to paste). Do NOT merge — wait for the user to say "merge".

DISCUSSION SOUNDBITE (2 sentences): `Program.main` is the application entry point and hands control to the form with `Application.Run(MainForm.buildForm ())`. `Tests.fsx` checks the pure contact operations without starting WinForms, while the README documents setup, usage, the team, and a merge-conflict example.
