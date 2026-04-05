namespace SmurfGame.Presentation.Views;

public partial class GameView : System.Windows.Controls.UserControl
{
    public GameView()
    {
        InitializeComponent();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        Focus();
        Keyboard.Focus(this);
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
    }

    private void OnPreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (DataContext is not ViewModels.GameViewModel vm)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.Up:
                vm.MoveUpCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.Down:
                vm.MoveDownCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.Left:
                vm.MoveLeftCommand.Execute(null);
                e.Handled = true;
                break;
            case Key.Right:
                vm.MoveRightCommand.Execute(null);
                e.Handled = true;
                break;
        }

        if (e.Handled)
        {
            Keyboard.Focus(this);
        }
    }

}
