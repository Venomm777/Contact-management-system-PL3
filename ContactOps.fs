module ContactOps

open Domain
open Validation

// Concept: fold over an ordered Map — keys arrive ascending, so a single pass
// folds them into the smallest unused positive id.
let nextId (book: ContactBook) : int =
    book
    |> Map.fold (fun acc id _ -> if acc = id then id + 1 else acc) 1

// Concept: exhaustive pattern matching on Result — a validation Error
// short-circuits before the book is touched, an Ok builds a new Contact.
let addContact (name: string) (phone: string) (email: string) (book: ContactBook)
    : Result<ContactBook, string> =
    match validateFields book None name phone email with
    | Ok (n, p, e) ->
        let contact: Contact = { Id = nextId book; Name = n; Phone = p; Email = e }
        Ok (Map.add contact.Id contact book)
    | Error msg -> Error msg

// Concept: pattern matching on Option from Map.tryFind — absence becomes an
// explicit Error branch, and presence returns a new book via Map.remove.
let deleteContact (id: int) (book: ContactBook) : Result<ContactBook, string> =
    match Map.tryFind id book with
    | Some _ -> Ok (Map.remove id book)
    | None -> Error "Contact not found."
