module Domain

/// A single contact. Records give us immutable, named fields for free.
type Contact = {
    Id: int
    Name: string
    Phone: string
    Email: string
}

/// The whole address book is an immutable Map keyed by contact Id.
type ContactBook = Map<int, Contact>

/// Concept: immutable empty value — every session starts from this shared constant.
let emptyBook : ContactBook = Map.empty
