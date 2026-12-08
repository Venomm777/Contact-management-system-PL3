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
