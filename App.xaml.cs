using MoodTracker.Config;

namespace MoodTracker;

public partial class App : Microsoft.Maui.Controls.Application
{
    private readonly DatabaseConfig _databaseConfig;

    public App(DatabaseConfig databaseConfig)
    {
        InitializeComponent();

        _databaseConfig = databaseConfig;
        InitializeDatabase();

        MainPage = new MainPage();
    }

    private async void InitializeDatabase()
    {
        try
        {
            await _databaseConfig.InitializeDatabaseAsync();
        }
        catch (Exception ex)
        {
            // Log the error - in a real app, you'd use proper logging
            Console.WriteLine($"Database initialization failed: {ex.Message}");
        }
    }
}