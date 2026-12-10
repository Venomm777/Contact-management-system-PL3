module Update

open Domain
open Validation

// Concept: exhaustive pattern matching on Option and Result with immutable Map.add.
let updateContact (id: int) (name: string) (phone: string) (email: string) (book: ContactBook)
    : Result<ContactBook, string> =
    match Map.tryFind id book with
    | None -> Error "Contact not found."
    | Some _ ->
        match validateFields book (Some id) name phone email with
        | Ok (n, p, e) ->
            Ok (Map.add id { Id = id; Name = n; Phone = p; Email = e } book)
        | Error msg -> Error msg
