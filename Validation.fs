module Validation

open Domain

// Concept: guard clause — a pure predicate decides whether a value is acceptable.
let validateName (name: string) : Result<string, string> =
    if System.String.IsNullOrWhiteSpace name then
        Error "Name must not be empty."
    else
        Ok name

// Concept: predicate composition — digits-only and length rules combined with &&.
let validatePhone (phone: string) : Result<string, string> =
    let digitsOnly = phone |> Seq.forall (fun c -> System.Char.IsDigit c)
    let lengthOk = phone.Length >= 7 && phone.Length <= 15
    if digitsOnly && lengthOk then
        Ok phone
    else
        Error "Phone must contain only digits and be 7-15 characters long."

// Concept: structural check — minimal email shape via substring tests.
let validateEmail (email: string) : Result<string, string> =
    if email.Contains "@" && email.Contains "." then
        Ok email
    else
        Error "Email must contain '@' and '.'."

// Concept: immutable lookup — Map.exists scans the book without mutating it.
let phoneExists (book: ContactBook) (idBeingEdited: int option) (phone: string) : bool =
    book
    |> Map.exists (fun id contact ->
        contact.Phone = phone &&
        match idBeingEdited with
        | Some editedId -> id <> editedId
        | None -> true)
