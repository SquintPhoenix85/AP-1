using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using UI.Services;

namespace UI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider? _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                var localApplicationDataPath =
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                var databasePath = DatabasePathResolver.Resolve(
                    localApplicationDataPath,
                    AppContext.BaseDirectory);
                var services = new ServiceCollection();
                AppServiceRegistration.ConfigureServices(services, databasePath, localApplicationDataPath);

                _serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions
                {
                    ValidateScopes = true,
                    ValidateOnBuild = true
                });

                AppServiceRegistration.InitializeDatabase(
                    _serviceProvider.GetRequiredService<IServiceScopeFactory>());

                var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
                mainWindow.Show();
            }
            catch (Exception exception)
            {
                _serviceProvider?.Dispose();
                _serviceProvider = null;

                MessageBox.Show(
                    $"No se pudo iniciar la aplicación ni abrir la base de datos. {exception.Message}",
                    "Error de inicio",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown(-1);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}