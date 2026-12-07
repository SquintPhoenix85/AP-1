using System.IO;

namespace UI.Services;

public static class DatabasePathResolver
{
    private const string ApplicationDirectoryName = "PresupuestosConstructora";
    private const string DatabaseFileName = "presupuestos.db";

    public static string GetApplicationDataDirectory(string localApplicationDataPath)
    {
        return Path.Combine(localApplicationDataPath, ApplicationDirectoryName);
    }

    public static string Resolve(string localApplicationDataPath, string applicationBasePath)
    {
        var applicationDataDirectory = GetApplicationDataDirectory(localApplicationDataPath);
        var userDatabasePath = Path.Combine(applicationDataDirectory, DatabaseFileName);
        var legacyDatabasePath = Path.Combine(applicationBasePath, DatabaseFileName);

        var userDatabaseExists = FileExists(userDatabasePath);
        var legacyDatabaseExists = FileExists(legacyDatabasePath);

        if (userDatabaseExists && legacyDatabaseExists)
        {
            throw new InvalidOperationException(
                $"Se encontraron dos bases de datos y no se seleccionó ninguna para evitar perder datos: " +
                $"'{userDatabasePath}' y '{legacyDatabasePath}'. Resuelva el conflicto manualmente antes de iniciar.");
        }

        if (legacyDatabaseExists)
        {
            return legacyDatabasePath;
        }

        Directory.CreateDirectory(applicationDataDirectory);
        return userDatabasePath;
    }

    private static bool FileExists(string path)
    {
        try
        {
            var attributes = File.GetAttributes(path);
            if ((attributes & FileAttributes.Directory) != 0)
            {
                throw new IOException($"La ruta de la base de datos es un directorio: '{path}'.");
            }

            return true;
        }
        catch (FileNotFoundException)
        {
            return false;
        }
        catch (DirectoryNotFoundException)
        {
            return false;
        }
    }
}