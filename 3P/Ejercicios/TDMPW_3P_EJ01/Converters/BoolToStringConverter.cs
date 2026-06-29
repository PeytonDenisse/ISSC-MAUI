
using System.Globalization;

namespace TDMPW_3P_EJ01.Converters
{
	public class BoolToStringConverter : IValueConverter
	{
		public object Convert(object value, Type targetType,
		object parameter, CultureInfo culture)
		{
			return (bool)value ? "Completada" : "Pendiente;";
		}

		public object ConvertBack(object value, Type targetType,
		object parameter, CultureInfo culture ){
			throw new NotImplementedException();
		}
	}

}