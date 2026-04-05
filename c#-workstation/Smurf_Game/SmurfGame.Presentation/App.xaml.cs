using Microsoft.EntityFrameworkCore;
using SmurfGame.Data.Data;
using SmurfGame.Data.Services;
using SmurfGame.Presentation.ViewModels;

namespace SmurfGame.Presentation;

public partial class App : System.Windows.Application
{
    private const string ConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=SmurfGameDb;Trusted_Connection=True;TrustServerCertificate=True;";

    private void OnStartup(object sender, StartupEventArgs e)
    {
        var options = new DbContextOptionsBuilder<SmurfGameContext>()
            .UseSqlServer(ConnectionString)
            .Options;

        var context = new SmurfGameContext(options);
        IGameLogicService gameLogicService = new GameLogicService(context);

        var window = new MainWindow
        {
            DataContext = new MainViewModel(gameLogicService)
        };

        window.Show();
    }
}
