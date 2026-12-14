using WisdomNotes.Models;
using WisdomNotes.Storage;

namespace WisdomNotes.Tests;

public sealed class SqliteNoteRepositoryTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "WisdomNotesTests", Guid.NewGuid().ToString("N"));

    public SqliteNoteRepositoryTests()
    {
        Directory.CreateDirectory(_directory);
    }

    [Fact]
    public void AddUpdateDelete_AndGetAll_PersistNotesAndTags()
    {
        var repository = CreateRepository();
        var original = new Note
        {
            Text = "A useful thought",
            CreatedAt = new DateTimeOffset(2026, 4, 1, 10, 0, 0, TimeSpan.Zero),
            Tags = ["learning", "ideas"],
        };

        repository.Add(original);

        var loaded = Assert.Single(repository.GetAll());
        Assert.Equal(original.Id, loaded.Id);
        Assert.Equal(original.CreatedAt, loaded.CreatedAt);
        Assert.Equal(original.Tags, loaded.Tags);
        var found = repository.Find(original.Id);
        Assert.NotNull(found);
        Assert.Equal(original.Id, found.Id);
        Assert.Equal(original.Text, found.Text);
        Assert.Equal(original.Tags, found.Tags);

        var updated = loaded with { Text = "An updated thought", Tags = ["revised"] };
        repository.Update(updated);

        var persistedUpdate = Assert.Single(repository.GetAll());
        Assert.Equal(updated.Text, persistedUpdate.Text);
        Assert.Equal(["revised"], persistedUpdate.Tags);
        Assert.True(repository.Delete(original.Id));
        Assert.False(repository.Delete(original.Id));
        Assert.Empty(repository.GetAll());
        Assert.Equal(0, repository.Count);
    }

    [Fact]
    public void Search_MatchesTextAndTagsCaseInsensitivelyAndLiterally()
    {
        var repository = CreateRepository();
        repository.Add(new Note { Text = "A % special thought", Tags = ["Personal Growth"] });
        repository.Add(new Note { Text = "An unrelated note", Tags = ["work"] });

        Assert.Equal("A % special thought", Assert.Single(repository.Search("%")).Text);
        Assert.Equal("A % special thought", Assert.Single(repository.Search("GROW")).Text);
        Assert.Equal("A % special thought", Assert.Single(repository.Search("special")).Text);
        Assert.Empty(repository.Search("_"));

        repository.Add(new Note { Text = "A CAFÉ break" });
        Assert.Equal("A CAFÉ break", Assert.Single(repository.Search("café")).Text);
    }

    [Fact]
    public void Constructor_CreatesDatabaseAutomatically()
    {
        var path = Path.Combine(_directory, "nested", "notes.db");

        var repository = new SqliteNoteRepository(path);

        Assert.True(File.Exists(path));
        Assert.Equal(0, repository.Count);
    }

    [Fact]
    public void Constructor_MigratesJsonOnceAndKeepsBackup()
    {
        var databasePath = Path.Combine(_directory, "notes.db");
        var jsonPath = Path.Combine(_directory, "notes.json");
        var original = new[]
        {
            new Note
            {
                Id = Guid.NewGuid(),
                Text = "Imported note",
                CreatedAt = new DateTimeOffset(2026, 4, 1, 10, 0, 0, TimeSpan.Zero),
                Tags = ["legacy", "ideas"],
            },
        };
        new JsonNoteStore(jsonPath).Save(original);
        var originalJson = File.ReadAllBytes(jsonPath);

        var firstRepository = new SqliteNoteRepository(databasePath, jsonPath);
        var secondRepository = new SqliteNoteRepository(databasePath, jsonPath);

        var migrated = Assert.Single(secondRepository.GetAll());
        Assert.Equal(original[0].Id, migrated.Id);
        Assert.Equal(original[0].Text, migrated.Text);
        Assert.Equal(original[0].Tags, migrated.Tags);
        Assert.Equal(1, firstRepository.Count);
        Assert.Equal(originalJson, File.ReadAllBytes(jsonPath + ".bak"));
    }

    [Fact]
    public void Constructor_InvalidJsonFailsWithoutMarkingMigrationComplete()
    {
        var databasePath = Path.Combine(_directory, "notes.db");
        var jsonPath = Path.Combine(_directory, "notes.json");
        File.WriteAllText(jsonPath, "{ invalid");

        Assert.Throws<System.Text.Json.JsonException>(() => new SqliteNoteRepository(databasePath, jsonPath));

        File.WriteAllText(jsonPath, """[{"id":"00000000-0000-0000-0000-000000000001","text":"Recovered"}]""");
        var repository = new SqliteNoteRepository(databasePath, jsonPath);
        Assert.Equal("Recovered", Assert.Single(repository.GetAll()).Text);
    }

    private SqliteNoteRepository CreateRepository() =>
        new(Path.Combine(_directory, Guid.NewGuid().ToString("N") + ".db"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }
}
