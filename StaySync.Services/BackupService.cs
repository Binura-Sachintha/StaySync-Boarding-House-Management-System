using StaySync.Common;

namespace StaySync.Services;

public class BackupService
{
    public OperationResult BackupDatabase(string backupFilePath)
    {
        if (string.IsNullOrWhiteSpace(backupFilePath))
        {
            return OperationResult.Fail("Backup file path is required.");
        }

        var databasePath = AppPaths.GetDatabasePath();
        if (!File.Exists(databasePath))
        {
            return OperationResult.Fail("Database file was not found. Initialize the application first.");
        }

        try
        {
            var directory = Path.GetDirectoryName(backupFilePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.Copy(databasePath, backupFilePath, overwrite: true);

            return OperationResult.Ok($"Database backed up successfully to {backupFilePath}.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail($"Failed to backup database: {ex.Message}");
        }
    }

    public OperationResult RestoreDatabase(string backupFilePath)
    {
        if (string.IsNullOrWhiteSpace(backupFilePath))
        {
            return OperationResult.Fail("Backup file path is required.");
        }

        if (!File.Exists(backupFilePath))
        {
            return OperationResult.Fail("The selected backup file does not exist.");
        }

        var databasePath = AppPaths.GetDatabasePath();
        AppPaths.GetAppDataFolder();

        try
        {
            File.Copy(backupFilePath, databasePath, overwrite: true);

            return OperationResult.Ok("Database restored successfully. Restart the application to use the restored data.");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail($"Failed to restore database: {ex.Message}");
        }
    }
}
