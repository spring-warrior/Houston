# Wisdom Notes

Wisdom Notes is a small C# console app for collecting personal insights, ideas, reflections, and lessons learned.

## Status

**Milestone 4 implemented.** The app supports creating, viewing, searching, editing, and deleting notes with local persistence and tests.

## Features

- Add a note
- List saved notes (newest first, with timestamp and short ID)
- Search notes by keyword (case-insensitive, partial match)
- Edit a note by its displayed ID
- Delete a note by its displayed ID, with confirmation
- Local JSON persistence (notes survive restarts)
- Safe input handling (blank notes rejected, EOF/redirected input exits gracefully)

## Tech stack

- C# / .NET 10 (`net10.0`)
- Console app (single-user, local)
- JSON file storage (atomic write)
- xUnit tests
- GitHub Actions CI (`dotnet build` + `dotnet test`)

## Quick start

Prerequisite: [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
# build
dotnet build WisdomNotes.sln

# run tests
dotnet test WisdomNotes.sln

# run the app
dotnet run --project src/WisdomNotes/WisdomNotes.csproj
```

## Usage

Menu options:

1. **Add note** - enter text to save a note
2. **List notes** - show all notes, newest first
3. **Search notes** - find notes containing a keyword
4. **Edit note** - enter the note's displayed ID and replacement text
5. **Delete note** - enter the note's displayed ID and confirm deletion
6. **Exit**

Example session:

```text
=== Wisdom Notes ===
1. Add note
2. List notes
3. Search notes
4. Exit

Choose: 1
Enter note: Small habits compound.
Note saved.
```

## Data storage

By default, notes are stored in a local JSON file:

- **Default path:** `<LocalApplicationData>/WisdomNotes/notes.json`
  - Linux (typical): `~/.local/share/WisdomNotes/notes.json`
  - macOS (typical): `~/Library/Application Support/WisdomNotes/notes.json`
  - Windows (typical): `%LOCALAPPDATA%\WisdomNotes\notes.json`

To use a custom storage file (useful for testing or a separate notebook):

```bash
dotnet run --project src/WisdomNotes/WisdomNotes.csproj -- /path/to/notes.json
```

To reset/delete all notes, remove the JSON file:

```bash
# Linux (default location)
rm -f ~/.local/share/WisdomNotes/notes.json
```

## Project structure

```text
.github/workflows/ci.yml          Build/test CI
src/WisdomNotes/                  Console app
  Models/Note.cs                  Note model (Id, Text, CreatedAt)
  Storage/INoteStore.cs           Storage abstraction
  Storage/JsonNoteStore.cs        JSON file store (atomic writes)
  NoteService.cs                  Note operations (add/list/search/update/delete)
  ConsoleApp.cs                   Console menu/UI
  Program.cs                      App entry point
tests/WisdomNotes.Tests/          xUnit tests
  JsonNoteStoreTests.cs           Persistence/file behavior tests
  NoteServiceTests.cs             Domain/service tests
  ConsoleAppTests.cs              Console flow tests
WisdomNotes.sln                   Solution
```

## MVP scope decisions

These decisions resolve the initial MVP open questions:

- **Storage:** local JSON file (no database) for simplicity and portability.
- **Interface:** CLI only.
- **Users:** single-user, local machine.
- **Milestone 4 includes:** create, list, search, edit, delete, persistence.
- **Deferred:** tags/categories, export, sync, multi-user, AI features.

## Acceptance criteria

The MVP is considered complete when:

- [x] A user can add a note from the console menu.
- [x] Notes are persisted to a local JSON file and remain available after restart.
- [x] A user can list all saved notes.
- [x] A user can search notes by keyword (case-insensitive).
- [x] A user can edit an existing note without changing its ID or creation time.
- [x] A user can delete an existing note after confirming.
- [x] Empty/whitespace notes are not saved.
- [x] Missing/corrupt storage file does not crash the app.
- [x] Automated tests cover core storage and note operations.
- [x] `dotnet build WisdomNotes.sln` succeeds with no warnings.
- [x] `dotnet test WisdomNotes.sln` passes.
- [x] README documents run steps and data location.

## Development

```bash
# restore/build/test (Release, same as CI)
dotnet restore WisdomNotes.sln
dotnet build WisdomNotes.sln --configuration Release --no-restore
dotnet test WisdomNotes.sln --configuration Release --no-build --verbosity normal
```

### Publish a local executable (optional)

```bash
# example: linux-x64 self-contained single-file publish
dotnet publish src/WisdomNotes/WisdomNotes.csproj \
  -c Release \
  -r linux-x64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -o ./artifacts/publish/linux-x64
```

Run the published binary from `./artifacts/publish/linux-x64/`.

## Roadmap

- **M1 (done):** persistent note core + tests
- **M2 (done):** search, list formatting, input hardening, README update
- **M3 (done):** CI, editorconfig, release-ready docs, MVP acceptance criteria
- **M4 (done):** edit/delete notes with persistence and confirmation
- **Next:** tags/categories, export to Markdown, richer search
