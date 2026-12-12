module Program

open System
open System.Windows.Forms

// Concept: entry point — the impure bootstrap that hands control to the form.
[<EntryPoint; STAThread>]
let main _ =
    Application.Run(MainForm.buildForm ())
    0
