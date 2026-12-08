module Search

open Domain

// Contract for the GUI layer:
//   - Results are always ordered by Id ascending (Map keys are kept sorted,
//     so Map.toList already yields that order).
//   - An empty or whitespace-only query returns EVERY contact.

// Concept: higher-order function + partial application — Map.filter takes a
// predicate, and the pipeline projects the filtered Map into a Contact list.
let searchByName (query: string) (book: ContactBook) : Contact list =
    let q = query.Trim()
    book
    |> Map.filter (fun _ contact ->
        contact.Name.Contains(q, System.StringComparison.OrdinalIgnoreCase))
    |> Map.toList
    |> List.map snd

// Concept: pipeline over an immutable Map — read-only filtering with a
// substring predicate passed to Map.filter; the book is never modified.
let searchByPhone (query: string) (book: ContactBook) : Contact list =
    let q = query.Trim()
    book
    |> Map.filter (fun _ contact -> contact.Phone.Contains q)
    |> Map.toList
    |> List.map snd
