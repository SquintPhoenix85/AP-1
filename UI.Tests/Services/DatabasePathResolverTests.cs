using UI.Services;

namespace UI.Tests.Services;

[TestClass]
public class DatabasePathResolverTests
{
    [TestMethod]
    public void Resolve_WhenNoDatabaseExists_UsesPerUserDirectory()
    {
        using var directories = new TemporaryDirectories();

        var databasePath = DatabasePathResolver.Resolve(directories.LocalApplicationData, directories.ApplicationBase);

        Assert.AreEqual(
            Path.Combine(directories.LocalApplicationData, "PresupuestosConstructora", "presupuestos.db"),
            databasePath);
        Assert.IsTrue(Directory.Exists(Path.GetDirectoryName(databasePath)));
        Assert.IsFalse(File.Exists(databasePath));
    }

    [TestMethod]
    public void Resolve_WhenOnlyLegacyDatabaseExists_UsesLegacyDatabase()
    {
        using var directories = new TemporaryDirectories();
        var legacyDatabasePath = Path.Combine(directories.ApplicationBase, "presupuestos.db");
        File.WriteAllText(legacyDatabasePath, "existing database placeholder");

        var databasePath = DatabasePathResolver.Resolve(directories.LocalApplicationData, directories.ApplicationBase);

        Assert.AreEqual(legacyDatabasePath, databasePath);
        Assert.IsFalse(Directory.Exists(Path.Combine(directories.LocalApplicationData, "PresupuestosConstructora")));
    }

    [TestMethod]
    public void Resolve_WhenOnlyPerUserDatabaseExists_UsesPerUserDatabase()
    {
        using var directories = new TemporaryDirectories();
        var localDirectory = Path.Combine(directories.LocalApplicationData, "PresupuestosConstructora");
        Directory.CreateDirectory(localDirectory);
        var userDatabasePath = Path.Combine(localDirectory, "presupuestos.db");
        File.WriteAllText(userDatabasePath, "user database");

        var databasePath = DatabasePathResolver.Resolve(directories.LocalApplicationData, directories.ApplicationBase);

        Assert.AreEqual(userDatabasePath, databasePath);
        Assert.AreEqual("user database", File.ReadAllText(userDatabasePath));
    }

    [TestMethod]
    public void Resolve_WhenBothDatabasesExist_ReportsConflictWithoutChangingEitherFile()
    {
        using var directories = new TemporaryDirectories();
        var localDirectory = Path.Combine(directories.LocalApplicationData, "PresupuestosConstructora");
        Directory.CreateDirectory(localDirectory);
        var userDatabasePath = Path.Combine(localDirectory, "presupuestos.db");
        var legacyDatabasePath = Path.Combine(directories.ApplicationBase, "presupuestos.db");
        File.WriteAllText(userDatabasePath, "user database");
        File.WriteAllText(legacyDatabasePath, "legacy database");

        var exception = Assert.ThrowsExactly<InvalidOperationException>(() =>
            DatabasePathResolver.Resolve(directories.LocalApplicationData, directories.ApplicationBase));

        StringAssert.Contains(exception.Message, userDatabasePath);
        StringAssert.Contains(exception.Message, legacyDatabasePath);
        Assert.AreEqual("user database", File.ReadAllText(userDatabasePath));
        Assert.AreEqual("legacy database", File.ReadAllText(legacyDatabasePath));
    }

    private sealed class TemporaryDirectories : IDisposable
    {
        private readonly string _root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        public string LocalApplicationData => Path.Combine(_root, "LocalAppData");
        public string ApplicationBase => Path.Combine(_root, "Application");

        public TemporaryDirectories()
        {
            Directory.CreateDirectory(ApplicationBase);
        }

        public void Dispose()
        {
            Directory.Delete(_root, recursive: true);
        }
    }
}