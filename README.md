# abbas

## Student Registration Form

A C# .NET 8 Windows Forms application with a custom GDI+ theme.

### Features

- Personal and academic registration fields
- TextBox, ComboBox, DateTimePicker, RadioButton, CheckedListBox and CheckBox controls
- Input validation and clear-form action
- GDI+ gradient header, rounded panels and rounded buttons with hover/pressed states
- Saved records tab with a DataGridView
- Local JSON storage and CSV export

### Run on Windows

Open `StudentRegistrationForm.sln` in Visual Studio 2022, or run:

```powershell
dotnet restore
dotnet build
dotnet run --project src/StudentRegistration/StudentRegistration.csproj
```

Records are stored in `%LOCALAPPDATA%\StudentRegistration\registrations.json`.

### Build

```bash
dotnet build StudentRegistrationForm.sln
```
