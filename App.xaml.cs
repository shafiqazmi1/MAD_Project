using ClassFix.Services;

namespace ClassFix;

public partial class App : Application
{
    public static DatabaseService Database { get; private set; }

    public App()
    {
        InitializeComponent();

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "reports.db3");
        Database = new DatabaseService(dbPath);

        MainPage = new NavigationPage(new SplashPage());
    }


}
