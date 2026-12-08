module ContactOps

open Domain
open Validation

// Concept: fold over an ordered Map — keys arrive ascending, so a single pass
// folds them into the smallest unused positive id.
let nextId (book: ContactBook) : int =
    book
    |> Map.fold (fun acc id _ -> if acc = id then id + 1 else acc) 1
