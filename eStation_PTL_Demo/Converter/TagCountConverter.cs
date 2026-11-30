using System.Globalization;
using System.Windows.Data;

namespace eStation_PTL_Demo.Converter
{
    /// <summary>
    /// AP status converter
    /// </summary>
    [ValueConversion(typeof(bool), typeof(string))]
    public class TagCountConverter : IValueConverter
    {
        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            return $"Tags List({System.Convert.ToInt32(value)})";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return 0;
        }
        #endregion
    }
}
