# Wisdom Notes

Wisdom Notes is a small C# console app for collecting personal insights, ideas, reflections, and lessons learned.

## Status

**Milestone 6 implemented.** The app supports creating, organizing, searching, editing, deleting, and exporting notes with SQLite persistence, safe JSON migration, and tests.

## Features

- Add a note with optional comma-separated tags (normalized to lowercase, duplicates removed)
- List saved notes (newest first, with timestamp and short ID)
- Search note text and tags by keyword (case-insensitive, partial match)
- Edit a note by its displayed ID
- Delete a note by its displayed ID, with confirmation
- Export all notes to Markdown, including creation timestamps and tags
- Local SQLite persistence with relational tags (notes survive restarts)
- Automatic one-time migration from legacy JSON, with a `.bak` backup
- Safe input handling (blank notes rejected, EOF/redirected input exits gracefully)

## Tech stack

- C# / .NET 10 (`net10.0`)
- Console app (single-user, local)
- SQLite (`Microsoft.Data.Sqlite`) storage
- Repository abstraction for storage-independent business logic; JSON repository retained for legacy use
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

1. **Add note** - enter text and optional comma-separated tags
2. **List notes** - show all notes, newest first
3. **Search notes** - find notes containing a keyword in their text or tags
4. **Edit note** - enter the note's displayed ID and replacement text
5. **Delete note** - enter the note's displayed ID and confirm deletion
6. **Export Markdown** - save all notes to a Markdown file
7. **Exit**

Example session:

```text
=== Wisdom Notes ===
1. Add note
2. List notes
3. Search notes
4. Edit note
5. Delete note
6. Export Markdown
7. Exit

Choose: 1
Enter note: Small habits compound.
Enter tags (comma-separated, optional): habits, reflection
Note saved.
```

## Data storage

By default, notes are stored in a local SQLite database:

- **Default path:** `<LocalApplicationData>/WisdomNotes/notes.db`
  - Linux (typical): `~/.local/share/WisdomNotes/notes.db`
  - macOS (typical): `~/Library/Application Support/WisdomNotes/notes.db`
  - Windows (typical): `%LOCALAPPDATA%\WisdomNotes\notes.db`

The first run also checks for `<LocalApplicationData>/WisdomNotes/notes.json`. If found, notes are imported in a SQLite transaction and the original is copied to `notes.json.bak` before import. Import completion is recorded in the database, so later runs do not repeat it. The original JSON remains unchanged. If import fails (for example, because the JSON is malformed), startup reports the error and the source and backup remain available for recovery.

To use a custom database path (useful for testing or a separate notebook):

```bash
dotnet run --project src/WisdomNotes/WisdomNotes.csproj -- /path/to/notes.db
```

For backward compatibility, a custom `.json` path is treated as the legacy import source and the SQLite database is created alongside it with a `.db` extension.

To reset/delete all notes, remove the database file:

```bash
# Linux (default location)
rm -f ~/.local/share/WisdomNotes/notes.db
```

### Storage architecture

`NoteService` depends on `INoteRepository`, not a storage implementation. `SqliteNoteRepository` is used by the console app and performs CRUD and case-insensitive partial text/tag search in SQLite. `JsonNoteRepository` adapts the retained `JsonNoteStore` for legacy or test scenarios. SQLite initializes its `Notes`, `Tags`, and `NoteTags` tables automatically; tags are stored relationally and linked to notes.

## Project structure

```text
.github/workflows/ci.yml          Build/test CI
src/WisdomNotes/                  Console app
  Models/Note.cs                  Note model (Id, Text, CreatedAt, Tags)
  Storage/INoteRepository.cs      Repository abstraction
  Storage/SqliteNoteRepository.cs SQLite storage and JSON migration
  Storage/JsonNoteRepository.cs   Legacy repository adapter
  Storage/INoteStore.cs           Legacy JSON store contract
  Storage/JsonNoteStore.cs        Legacy JSON file store (atomic writes)
  NoteService.cs                  Note operations (add/list/search/update/delete)
  MarkdownNoteExporter.cs         Markdown generation and file export
  ConsoleApp.cs                   Console menu/UI
  Program.cs                      App entry point
tests/WisdomNotes.Tests/          xUnit tests
  JsonNoteStoreTests.cs           Legacy JSON persistence tests
  SqliteNoteRepositoryTests.cs    SQLite CRUD, search, and migration tests
  NoteServiceTests.cs             Domain/service tests
  ConsoleAppTests.cs              Console flow tests
WisdomNotes.sln                   Solution
```

## MVP scope decisions

These decisions resolve the initial MVP open questions:

- **Storage:** local SQLite database, with automatic migration from the prior JSON file.
- **Interface:** CLI only.
- **Users:** single-user, local machine.
- **Milestone 5 includes:** create, list, search text and tags, edit, delete, persistence, Markdown export.
- **Deferred:** sync, multi-user, AI features.

## Acceptance criteria

The MVP is considered complete when:

- [x] A user can add a note from the console menu.
- [x] Notes are persisted to a local SQLite database and remain available after restart.
- [x] A user can list all saved notes.
- [x] A user can search notes by keyword (case-insensitive).
- [x] Notes support normalized tags, persisted across restarts and searchable.
- [x] All notes can be exported to Markdown with timestamps and tags.
- [x] A user can edit an existing note without changing its ID or creation time.
- [x] A user can delete an existing note after confirming.
- [x] Empty/whitespace notes are not saved.
- [x] Legacy JSON data is backed up and migrated transactionally.
- [x] SQLite tables are created automatically on first run.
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
- **M5 (done):** tags, rich search, Markdown export
- **M6 (done):** SQLite repository, relational tags, safe JSON migration, repository integration tests
