namespace SmurfGame.Presentation.Controls;

public partial class HealthBarControl : System.Windows.Controls.UserControl
{
    public static readonly DependencyProperty HealthRatioProperty = DependencyProperty.Register(
        nameof(HealthRatio), typeof(double), typeof(HealthBarControl), new PropertyMetadata(0d, OnHealthRatioChanged));

    public static readonly DependencyProperty HealthTextProperty = DependencyProperty.Register(
        nameof(HealthText), typeof(string), typeof(HealthBarControl), new PropertyMetadata("0 / 0"));

    public static readonly DependencyProperty FillWidthProperty = DependencyProperty.Register(
        nameof(FillWidth), typeof(double), typeof(HealthBarControl), new PropertyMetadata(0d));

    public double HealthRatio
    {
        get => (double)GetValue(HealthRatioProperty);
        set => SetValue(HealthRatioProperty, value);
    }

    public string HealthText
    {
        get => (string)GetValue(HealthTextProperty);
        set => SetValue(HealthTextProperty, value);
    }

    public double FillWidth
    {
        get => (double)GetValue(FillWidthProperty);
        set => SetValue(FillWidthProperty, value);
    }

    public HealthBarControl()
    {
        InitializeComponent();
        SizeChanged += (_, _) => RecalculateWidth();
    }

    private static void OnHealthRatioChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is HealthBarControl control)
        {
            control.RecalculateWidth();
        }
    }

    private void RecalculateWidth()
    {
        var ratio = Math.Clamp(HealthRatio, 0, 1);
        FillWidth = ActualWidth * ratio;
    }
}
