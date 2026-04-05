namespace SmurfGame.Presentation.Converters;

public class IsPlayerCellConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 4)
        {
            return false;
        }

        if (values[0] is int cellX &&
            values[1] is int cellY &&
            values[2] is int playerX &&
            values[3] is int playerY)
        {
            return cellX == playerX && cellY == playerY;
        }

        return false;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
