module MainForm

open System.Drawing
open System.Windows.Forms
open Domain

// Concept: controlled impurity — the form owns the session's single mutable ContactBook.
let buildForm () : Form =
    let mutable book = emptyBook
    let form =
        new Form(
            Text = "Contact Management System",
            Width = 1000,
            Height = 700,
            MinimumSize = Size(800, 500))

    let root = new TableLayoutPanel(Dock = DockStyle.Fill, Padding = Padding(10), ColumnCount = 1, RowCount = 3)
    root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100.0f)) |> ignore
    root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58.0f)) |> ignore
    root.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f)) |> ignore

    let inputs = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 8, RowCount = 2)
    [| 8.0f; 17.0f; 8.0f; 17.0f; 8.0f; 17.0f; 8.0f; 17.0f |]
    |> Array.iter (fun width -> inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width)) |> ignore)
    inputs.RowStyles.Add(new RowStyle(SizeType.Percent, 45.0f)) |> ignore
    inputs.RowStyles.Add(new RowStyle(SizeType.Percent, 55.0f)) |> ignore

    let nameInput = new TextBox(Dock = DockStyle.Fill)
    let phoneInput = new TextBox(Dock = DockStyle.Fill)
    let emailInput = new TextBox(Dock = DockStyle.Fill)
    let searchInput = new TextBox(Dock = DockStyle.Fill)
    let nameLabel = new Label(Text = "Name", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft)
    let phoneLabel = new Label(Text = "Phone", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft)
    let emailLabel = new Label(Text = "Email", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft)
    let searchLabel = new Label(Text = "Search", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft)

    inputs.Controls.Add(nameLabel, 0, 0)
    inputs.Controls.Add(nameInput, 1, 0)
    inputs.Controls.Add(phoneLabel, 2, 0)
    inputs.Controls.Add(phoneInput, 3, 0)
    inputs.Controls.Add(emailLabel, 4, 0)
    inputs.Controls.Add(emailInput, 5, 0)
    inputs.Controls.Add(searchLabel, 6, 0)
    inputs.Controls.Add(searchInput, 7, 0)
    inputs.SetRowSpan(nameLabel, 2)
    inputs.SetRowSpan(nameInput, 2)
    inputs.SetRowSpan(phoneLabel, 2)
    inputs.SetRowSpan(phoneInput, 2)
    inputs.SetRowSpan(emailLabel, 2)
    inputs.SetRowSpan(emailInput, 2)
    inputs.SetRowSpan(searchLabel, 2)
    inputs.SetRowSpan(searchInput, 2)

    let actions = new FlowLayoutPanel(Dock = DockStyle.Fill, WrapContents = true)
    let addButton = new Button(Text = "Add", AutoSize = true)
    let updateButton = new Button(Text = "Update", AutoSize = true)
    let deleteButton = new Button(Text = "Delete", AutoSize = true)
    let searchNameButton = new Button(Text = "Search by Name", AutoSize = true)
    let searchPhoneButton = new Button(Text = "Search by Phone", AutoSize = true)
    let showAllButton = new Button(Text = "Show All", AutoSize = true)
    [ addButton; updateButton; deleteButton; searchNameButton; searchPhoneButton; showAllButton ]
    |> List.iter (fun button -> actions.Controls.Add(button))

    let contactsList =
        new ListView(
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            MultiSelect = false,
            HideSelection = false)
    contactsList.Columns.Add("Id", 70) |> ignore
    contactsList.Columns.Add("Name", 220) |> ignore
    contactsList.Columns.Add("Phone", 150) |> ignore
    contactsList.Columns.Add("Email", 280) |> ignore

    root.Controls.Add(inputs, 0, 0)
    root.Controls.Add(actions, 0, 1)
    root.Controls.Add(contactsList, 0, 2)
    form.Controls.Add(root)

    // Concept: projection from an immutable Map into ordered ListView rows.
    let refresh (contacts: Contact list) : unit =
        contactsList.Items.Clear()
        contacts
        |> List.iter (fun contact ->
            let item = new ListViewItem(contact.Id.ToString())
            item.SubItems.Add(contact.Name) |> ignore
            item.SubItems.Add(contact.Phone) |> ignore
            item.SubItems.Add(contact.Email) |> ignore
            item.Tag <- box contact.Id
            contactsList.Items.Add(item) |> ignore)

    contactsList.SelectedIndexChanged.Add(fun _ ->
        if contactsList.SelectedItems.Count > 0 then
            let item = contactsList.SelectedItems.[0]
            match item.Tag with
            | :? int as id ->
                match Map.tryFind id book with
                | Some contact ->
                    nameInput.Text <- contact.Name
                    phoneInput.Text <- contact.Phone
                    emailInput.Text <- contact.Email
                | None -> MessageBox.Show("Selected contact was not found.") |> ignore
            | _ -> MessageBox.Show("Could not read the selected contact.") |> ignore)

    addButton.Click.Add(fun _ ->
        match ContactOps.addContact nameInput.Text phoneInput.Text emailInput.Text book with
        | Ok updatedBook ->
            book <- updatedBook
            refresh (book |> Map.toList |> List.map snd)
        | Error message -> MessageBox.Show(message) |> ignore)

    updateButton.Click.Add(fun _ ->
        match contactsList.SelectedItems.Count with
        | 0 -> MessageBox.Show("Select a contact to update.") |> ignore
        | _ ->
            match contactsList.SelectedItems.[0].Tag with
            | :? int as id ->
                match Update.updateContact id nameInput.Text phoneInput.Text emailInput.Text book with
                | Ok updatedBook ->
                    book <- updatedBook
                    refresh (book |> Map.toList |> List.map snd)
                | Error message -> MessageBox.Show(message) |> ignore
            | _ -> MessageBox.Show("Could not read the selected contact.") |> ignore)

    deleteButton.Click.Add(fun _ ->
        match contactsList.SelectedItems.Count with
        | 0 -> MessageBox.Show("Select a contact to delete.") |> ignore
        | _ ->
            match contactsList.SelectedItems.[0].Tag with
            | :? int as id ->
                match MessageBox.Show(
                    form,
                    "Delete the selected contact?",
                    "Confirm deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) with
                | DialogResult.Yes ->
                    match ContactOps.deleteContact id book with
                    | Ok updatedBook ->
                        book <- updatedBook
                        refresh (book |> Map.toList |> List.map snd)
                    | Error message -> MessageBox.Show(message) |> ignore
                | DialogResult.No -> ()
                | _ -> ()
            | _ -> MessageBox.Show("Could not read the selected contact.") |> ignore)

    searchNameButton.Click.Add(fun _ ->
        Search.searchByName searchInput.Text book
        |> refresh)

    searchPhoneButton.Click.Add(fun _ ->
        Search.searchByPhone searchInput.Text book
        |> refresh)

    showAllButton.Click.Add(fun _ ->
        refresh (book |> Map.toList |> List.map snd))

    refresh (book |> Map.toList |> List.map snd)
    form
