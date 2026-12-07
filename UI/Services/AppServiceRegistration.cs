using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Presupuestos.Application.Interfaces;
using Presupuestos.Application.Services;
using Presupuestos.Domain.Interfaces;
using Presupuestos.Infrastructure.Data;
using Presupuestos.Infrastructure.Repositories;
using UI.ViewModels;

namespace UI.Services;

public static class AppServiceRegistration
{
    public static void ConfigureServices(
        IServiceCollection services,
        string databasePath,
        string localApplicationDataPath)
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        }.ToString();

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IMaterialRepository, MaterialRepository>();
        services.AddScoped<IAPURepository, APURepository>();
        services.AddScoped<IPresupuestoRepository, PresupuestoRepository>();
        services.AddScoped<IEquipoRepository, EquipoRepository>();
        services.AddScoped<IManoObraRepository, ManoObraRepository>();

        services.AddScoped<IMaterialService, MaterialService>();
        services.AddScoped<IAPUService, APUService>();
        services.AddScoped<IPresupuestoService, PresupuestoService>();

        services.AddSingleton(new ThemePreferenceStore(ThemePreferenceStore.GetSettingsPath(localApplicationDataPath)));
        services.AddSingleton<ISystemAppearanceProvider, WindowsSystemAppearanceProvider>();
        services.AddSingleton<ThemePreferenceService>();
        services.AddSingleton<IMaterialOperations, ScopedMaterialOperations>();
        services.AddSingleton<MaterialsViewModel>();
        services.AddSingleton<ShellViewModel>();
        services.AddTransient<MainWindow>();
    }

    public static void InitializeDatabase(IServiceScopeFactory scopeFactory)
    {
        using var scope = scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        context.Database.EnsureCreated();
    }
}