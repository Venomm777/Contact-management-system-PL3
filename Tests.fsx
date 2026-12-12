// Tests.fsx — assertions over the pure modules (no WinForms, headless).
// Run with: dotnet fsi Tests.fsx
#load "Domain.fs"
#load "Validation.fs"
#load "ContactOps.fs"
#load "Search.fs"
#load "Update.fs"

open Domain
open Validation
open ContactOps
open Search
open Update

let mutable failures = 0

// Concept: higher-order assertion helper — a predicate decides PASS/FAIL.
let check (name: string) (condition: bool) =
    if condition then
        printfn "PASS  %s" name
    else
        failures <- failures + 1
        printfn "FAIL  %s" name

let checkEqual (name: string) (expected: 'a) (actual: 'a) =
    if expected = actual then
        printfn "PASS  %s" name
    else
        failures <- failures + 1
        printfn "FAIL  %s (expected %A, got %A)" name expected actual

let sample: ContactBook =
    emptyBook
    |> Map.add 1 { Id = 1; Name = "Alice Smith"; Phone = "1234567"; Email = "alice@example.com" }
    |> Map.add 2 { Id = 2; Name = "Bob Jones"; Phone = "7654321"; Email = "bob@example.com" }

let gappy: ContactBook =
    emptyBook
    |> Map.add 1 { Id = 1; Name = "Alice Smith"; Phone = "1234567"; Email = "alice@example.com" }
    |> Map.add 3 { Id = 3; Name = "Carol White"; Phone = "9998887"; Email = "carol@example.com" }

let ids (contacts: Contact list) = contacts |> List.map (fun contact -> contact.Id)

// ---------------- Validation ----------------

match validateFields emptyBook None "" "1234567" "a@example.com" with
| Error _ -> check "validation rejects an empty name" true
| Ok _ -> check "validation rejects an empty name" false

match validateFields emptyBook None "Ann" "12ab567" "a@example.com" with
| Error _ -> check "validation rejects a non-digit phone" true
| Ok _ -> check "validation rejects a non-digit phone" false

match validateFields emptyBook None "Ann" "123" "a@example.com" with
| Error _ -> check "validation rejects a too-short phone" true
| Ok _ -> check "validation rejects a too-short phone" false

match validateFields emptyBook None "Ann" "1234567" "no-at-sign" with
| Error _ -> check "validation rejects a malformed email" true
| Ok _ -> check "validation rejects a malformed email" false

match validateFields sample None "New Person" "1234567" "new@example.com" with
| Error _ -> check "validation rejects a duplicate phone when adding" true
| Ok _ -> check "validation rejects a duplicate phone when adding" false

match validateFields sample (Some 1) "Alice Smith" "1234567" "alice@example.com" with
| Ok (n, p, e) ->
    check "validation lets a contact keep its own phone when editing"
        (n = "Alice Smith" && p = "1234567" && e = "alice@example.com")
| Error _ -> check "validation lets a contact keep its own phone when editing" false

match validateFields sample (Some 2) "Bob Jones" "1234567" "bob@example.com" with
| Error _ -> check "validation rejects another contact's phone when editing" true
| Ok _ -> check "validation rejects another contact's phone when editing" false

match validateFields emptyBook None "Ann" "1234567890123456" "a@example.com" with
| Error _ -> check "validation rejects a phone longer than 15 digits" true
| Ok _ -> check "validation rejects a phone longer than 15 digits" false

match validateFields emptyBook None "Ann" "1234567" "no-at-sign.com" with
| Error _ -> check "validation rejects an email without '@'" true
| Ok _ -> check "validation rejects an email without '@'" false

match validateFields emptyBook None "Ann" "1234567" "a@nodot" with
| Error _ -> check "validation rejects an email without '.'" true
| Ok _ -> check "validation rejects an email without '.'" false

match validateFields emptyBook None "   " "1234567" "a@example.com" with
| Error _ -> check "validation rejects a whitespace-only name" true
| Ok _ -> check "validation rejects a whitespace-only name" false

// ---------------- nextId ----------------

checkEqual "nextId starts at 1 for an empty book" 1 (nextId emptyBook)
checkEqual "nextId continues after the largest id" 3 (nextId sample)
checkEqual "nextId fills the smallest gap" 2 (nextId gappy)

// ---------------- addContact ----------------

match addContact "Carol White" "5551234" "carol@example.com" emptyBook with
| Ok book ->
    check "addContact inserts the contact under id 1"
        (book.Count = 1 && (Map.find 1 book).Name = "Carol White")
| Error _ -> check "addContact inserts the contact under id 1" false

match addContact "" "5551234" "carol@example.com" emptyBook with
| Error _ -> check "addContact propagates a validation error" true
| Ok _ -> check "addContact propagates a validation error" false

match addContact "Dave" "1234567" "dave@example.com" sample with
| Error _ -> check "addContact refuses a duplicate phone" true
| Ok _ -> check "addContact refuses a duplicate phone" false

// ---------------- deleteContact ----------------

match deleteContact 1 sample with
| Ok book ->
    check "deleteContact removes the contact"
        (book.Count = 1 && not (Map.containsKey 1 book))
| Error _ -> check "deleteContact removes the contact" false

match deleteContact 99 sample with
| Error msg -> checkEqual "deleteContact reports a missing contact" "Contact not found." msg
| Ok _ -> check "deleteContact reports a missing contact" false

// ---------------- updateContact ----------------

match updateContact 1 "Alice Brown" "1234567" "alice.brown@example.com" sample with
| Ok book ->
    let updated = Map.find 1 book
    check "updateContact changes fields and keeps its own phone"
        (book.Count = 2 && updated.Name = "Alice Brown" && updated.Phone = "1234567")
| Error _ -> check "updateContact changes fields and keeps its own phone" false

match updateContact 99 "Nobody" "1112223" "nobody@example.com" sample with
| Error msg -> checkEqual "updateContact reports a missing contact" "Contact not found." msg
| Ok _ -> check "updateContact reports a missing contact" false

match updateContact 1 "Alice Smith" "7654321" "alice@example.com" sample with
| Error _ -> check "updateContact refuses another contact's phone" true
| Ok _ -> check "updateContact refuses another contact's phone" false

// ---------------- searchByName ----------------

checkEqual "searchByName matches a partial name case-insensitively" [ 1 ] (ids (searchByName "ali" sample))
checkEqual "searchByName matches an upper-case query" [ 1 ] (ids (searchByName "SMITH" sample))
checkEqual "searchByName returns every contact for an empty query" [ 1; 2 ] (ids (searchByName "  " sample))
checkEqual "searchByName returns nothing for an unknown query" [] (ids (searchByName "zzz" sample))
checkEqual "searchByName orders results by id" [ 1; 2; 5 ] (ids (searchByName "" (Map.add 5 { Id = 5; Name = "Alice Clone"; Phone = "1112223"; Email = "clone@example.com" } sample)))

// ---------------- searchByPhone ----------------

checkEqual "searchByPhone matches a partial number" [ 2 ] (ids (searchByPhone "765" sample))
checkEqual "searchByPhone returns every contact for an empty query" [ 1; 2 ] (ids (searchByPhone "" sample))
checkEqual "searchByPhone returns nothing for an unknown number" [] (ids (searchByPhone "000" sample))

// ---------------- summary ----------------

if failures = 0 then
    printfn ""
    printfn "All tests passed."
else
    printfn ""
    printfn "%d test(s) failed." failures
    exit 1
