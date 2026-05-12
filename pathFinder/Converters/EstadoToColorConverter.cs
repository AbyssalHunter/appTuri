using System.Globalization;

namespace pathFinder.Converters
{
    public class EstadoToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var estado = value as string;
            return estado switch
            {
                "Active" => Colors.Green,
                "Planned" => Colors.Orange,
                "Completed" => Colors.Gray,
                _ => Colors.Blue
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}