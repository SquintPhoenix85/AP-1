using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Presupuestos.Infrastructure.Data;
using UI.Services;

namespace UI.Tests.Services;

[TestClass]
public class AppServiceRegistrationTests
{
    [TestMethod]
    public void InitializeDatabase_CreatesDatabaseWithinDisposableScope()
    {
        using var database = new TemporaryDatabase();
        var databasePath = database.Path;
        var services = new ServiceCollection();
        AppServiceRegistration.ConfigureServices(services, databasePath, database.LocalApplicationDataPath);

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        AppServiceRegistration.InitializeDatabase(provider.GetRequiredService<IServiceScopeFactory>());

        Assert.IsTrue(File.Exists(databasePath));
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.IsTrue(context.Database.CanConnect());
    }

    [TestMethod]
    public void ScopedContext_IsNotResolvableFromRootAndIsDisposedWithItsScope()
    {
        using var database = new TemporaryDatabase();
        var databasePath = database.Path;
        var services = new ServiceCollection();
        AppServiceRegistration.ConfigureServices(services, databasePath, database.LocalApplicationDataPath);

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        Assert.ThrowsExactly<InvalidOperationException>(() => provider.GetRequiredService<AppDbContext>());

        var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Database.OpenConnection();
        var connection = context.Database.GetDbConnection();

        scope.Dispose();

        Assert.AreEqual(ConnectionState.Closed, connection.State);
    }

    private sealed class TemporaryDatabase : IDisposable
    {
        private readonly string _directory =
            System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        public string Path => System.IO.Path.Combine(_directory, "presupuestos.db");
        public string LocalApplicationDataPath => _directory;

        public TemporaryDatabase()
        {
            Directory.CreateDirectory(_directory);
        }

        public void Dispose()
        {
            SqliteConnection.ClearAllPools();
            Directory.Delete(_directory, recursive: true);
        }
    }
}