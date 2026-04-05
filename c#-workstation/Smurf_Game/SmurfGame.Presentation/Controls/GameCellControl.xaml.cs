using System.Windows.Media.Animation;

namespace SmurfGame.Presentation.Controls;

public partial class GameCellControl : System.Windows.Controls.UserControl
{
    public static readonly DependencyProperty SpriteUrlProperty = DependencyProperty.Register(
        nameof(SpriteUrl), typeof(string), typeof(GameCellControl), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty EntityNameProperty = DependencyProperty.Register(
        nameof(EntityName), typeof(string), typeof(GameCellControl), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
        nameof(IsActive), typeof(bool), typeof(GameCellControl), new PropertyMetadata(false, OnIsActiveChanged));

    public string SpriteUrl
    {
        get => (string)GetValue(SpriteUrlProperty);
        set => SetValue(SpriteUrlProperty, value);
    }

    public string EntityName
    {
        get => (string)GetValue(EntityNameProperty);
        set => SetValue(EntityNameProperty, value);
    }

    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    public GameCellControl()
    {
        InitializeComponent();
        RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
        RenderTransform = new ScaleTransform(1, 1);
    }

    private static void OnIsActiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not GameCellControl control || control.RenderTransform is not ScaleTransform scale)
        {
            return;
        }

        var isActive = (bool)e.NewValue;
        var toValue = isActive ? 1.12 : 1.0;
        var duration = TimeSpan.FromMilliseconds(90);

        var animX = new DoubleAnimation(toValue, duration)
        {
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        };

        var animY = new DoubleAnimation(toValue, duration)
        {
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        };

        scale.BeginAnimation(ScaleTransform.ScaleXProperty, animX);
        scale.BeginAnimation(ScaleTransform.ScaleYProperty, animY);
    }
}
