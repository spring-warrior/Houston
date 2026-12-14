using System.Globalization;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using WisdomNotes.Models;

namespace WisdomNotes.Storage;

public sealed class SqliteNoteRepository : INoteRepository
{
    private const string MigrationKey = "json-migration-complete";
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    private readonly string? _legacyJsonPath;
    private readonly string _connectionString;

    public SqliteNoteRepository(string databasePath, string? legacyJsonPath = null)
    {
        if (string.IsNullOrWhiteSpace(databasePath))
        {
            throw new ArgumentException("Database path must not be empty.", nameof(databasePath));
        }

        _legacyJsonPath = legacyJsonPath;
        var directory = Path.GetDirectoryName(Path.GetFullPath(databasePath));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true,
        };
        _connectionString = connectionString.ToString();

        InitializeDatabase();
        MigrateJsonIfNeeded();
    }

    public static string GetDefaultPath()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(appData))
        {
            appData = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        }

        return Path.Combine(appData, "WisdomNotes", "notes.db");
    }

    public IReadOnlyList<Note> GetAll() => ReadNotes(null, null);

    public IReadOnlyList<Note> Search(string query)
    {
        ArgumentNullException.ThrowIfNull(query);
        const string predicate = """
            WHERE contains_ordinal_ignore_case(n.Text, $query)
               OR EXISTS (
                    SELECT 1
                    FROM NoteTags nt
                    JOIN Tags t ON t.Id = nt.TagId
                    WHERE nt.NoteId = n.Id
                      AND contains_ordinal_ignore_case(t.Name, $query)
               )
            """;
        return ReadNotes(predicate, command => command.Parameters.AddWithValue("$query", query));
    }

    public Note? Find(Guid id) =>
        ReadNotes("WHERE n.Id = $id", command => command.Parameters.AddWithValue("$id", id.ToString("D")))
            .FirstOrDefault();

    public void Add(Note note)
    {
        ArgumentNullException.ThrowIfNull(note);
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        InsertNote(connection, transaction, note);
        transaction.Commit();
    }

    public void Update(Note note)
    {
        ArgumentNullException.ThrowIfNull(note);
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = """
                UPDATE Notes
                SET Text = $text, CreatedAt = $createdAt
                WHERE Id = $id
                """;
            AddNoteParameters(command, note);
            if (command.ExecuteNonQuery() == 0)
            {
                transaction.Rollback();
                return;
            }
        }

        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = "DELETE FROM NoteTags WHERE NoteId = $id";
            command.Parameters.AddWithValue("$id", note.Id.ToString("D"));
            command.ExecuteNonQuery();
        }

        InsertTags(connection, transaction, note);
        transaction.Commit();
    }

    public bool Delete(Guid id)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Notes WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id.ToString("D"));
        return command.ExecuteNonQuery() > 0;
    }

    public int Count
    {
        get
        {
            using var connection = OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM Notes";
            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }
    }

    private void InitializeDatabase()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Notes (
                Id TEXT PRIMARY KEY NOT NULL,
                Text TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Tags (
                Id INTEGER PRIMARY KEY,
                Name TEXT NOT NULL UNIQUE
            );
            CREATE TABLE IF NOT EXISTS NoteTags (
                NoteId TEXT NOT NULL REFERENCES Notes(Id) ON DELETE CASCADE,
                TagId INTEGER NOT NULL REFERENCES Tags(Id) ON DELETE CASCADE,
                Position INTEGER NOT NULL,
                PRIMARY KEY (NoteId, TagId)
            );
            CREATE TABLE IF NOT EXISTS AppMetadata (
                Key TEXT PRIMARY KEY NOT NULL,
                Value TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }

    private void MigrateJsonIfNeeded()
    {
        if (string.IsNullOrWhiteSpace(_legacyJsonPath) || !File.Exists(_legacyJsonPath))
        {
            return;
        }

        using var connection = OpenConnection();
        using (var checkCommand = connection.CreateCommand())
        {
            checkCommand.CommandText = "SELECT 1 FROM AppMetadata WHERE Key = $key";
            checkCommand.Parameters.AddWithValue("$key", MigrationKey);
            if (checkCommand.ExecuteScalar() is not null)
            {
                return;
            }
        }

        var backupPath = _legacyJsonPath + ".bak";
        if (!File.Exists(backupPath))
        {
            File.Copy(_legacyJsonPath, backupPath);
        }

        var json = File.ReadAllText(_legacyJsonPath);
        var notes = string.IsNullOrWhiteSpace(json)
            ? []
            : JsonSerializer.Deserialize<List<Note>>(json, JsonOptions) ?? [];

        using var transaction = connection.BeginTransaction();
        using (var checkCommand = connection.CreateCommand())
        {
            checkCommand.Transaction = transaction;
            checkCommand.CommandText = "SELECT 1 FROM AppMetadata WHERE Key = $key";
            checkCommand.Parameters.AddWithValue("$key", MigrationKey);
            if (checkCommand.ExecuteScalar() is not null)
            {
                transaction.Rollback();
                return;
            }
        }

        foreach (var note in notes)
        {
            InsertNote(connection, transaction, note, ignoreExisting: true);
        }

        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = "INSERT INTO AppMetadata (Key, Value) VALUES ($key, $value)";
            command.Parameters.AddWithValue("$key", MigrationKey);
            command.Parameters.AddWithValue("$value", DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture));
            command.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    private IReadOnlyList<Note> ReadNotes(string? predicate, Action<SqliteCommand>? addParameters)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"""
            SELECT n.Id, n.Text, n.CreatedAt, t.Name
            FROM Notes n
            LEFT JOIN NoteTags nt ON nt.NoteId = n.Id
            LEFT JOIN Tags t ON t.Id = nt.TagId
            {predicate}
            ORDER BY n.CreatedAt DESC, n.Id, nt.Position
            """;
        addParameters?.Invoke(command);

        var notes = new List<Note>();
        var tags = new List<string>();
        string? currentId = null;
        string? currentText = null;
        string? currentCreatedAt = null;

        void AddCurrent()
        {
            if (currentId is null || currentText is null || currentCreatedAt is null)
            {
                return;
            }

            notes.Add(new Note
            {
                Id = Guid.Parse(currentId),
                Text = currentText,
                CreatedAt = DateTimeOffset.Parse(currentCreatedAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                Tags = tags.ToList(),
            });
        }

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var id = reader.GetString(0);
            if (!string.Equals(id, currentId, StringComparison.Ordinal))
            {
                AddCurrent();
                currentId = id;
                currentText = reader.GetString(1);
                currentCreatedAt = reader.GetString(2);
                tags = [];
            }

            if (!reader.IsDBNull(3))
            {
                tags.Add(reader.GetString(3));
            }
        }

        AddCurrent();
        return notes;
    }

    private static void InsertNote(SqliteConnection connection, SqliteTransaction transaction, Note note, bool ignoreExisting = false)
    {
        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = ignoreExisting
                ? "INSERT OR IGNORE INTO Notes (Id, Text, CreatedAt) VALUES ($id, $text, $createdAt)"
                : "INSERT INTO Notes (Id, Text, CreatedAt) VALUES ($id, $text, $createdAt)";
            AddNoteParameters(command, note);
            command.ExecuteNonQuery();
        }

        InsertTags(connection, transaction, note);
    }

    private static void InsertTags(SqliteConnection connection, SqliteTransaction transaction, Note note)
    {
        for (var index = 0; index < note.Tags.Count; index++)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                INSERT INTO Tags (Name) VALUES ($name)
                ON CONFLICT(Name) DO NOTHING;
                INSERT INTO NoteTags (NoteId, TagId, Position)
                SELECT $noteId, Id, $position FROM Tags WHERE Name = $name;
                """;
            command.Parameters.AddWithValue("$name", note.Tags[index]);
            command.Parameters.AddWithValue("$noteId", note.Id.ToString("D"));
            command.Parameters.AddWithValue("$position", index);
            command.ExecuteNonQuery();
        }
    }

    private static void AddNoteParameters(SqliteCommand command, Note note)
    {
        command.Parameters.AddWithValue("$id", note.Id.ToString("D"));
        command.Parameters.AddWithValue("$text", note.Text);
        command.Parameters.AddWithValue("$createdAt", note.CreatedAt.ToString("O", CultureInfo.InvariantCulture));
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        connection.CreateFunction<string?, string?, bool>(
            "contains_ordinal_ignore_case",
            (value, query) => value?.Contains(query ?? string.Empty, StringComparison.OrdinalIgnoreCase) == true);
        return connection;
    }
}
