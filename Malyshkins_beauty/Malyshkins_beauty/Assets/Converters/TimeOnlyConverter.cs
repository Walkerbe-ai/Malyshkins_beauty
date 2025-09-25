using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malyshkins_beauty.Assets.Converters
{
    public class TimeOnlyConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is TimeOnly time)
			{
				// Формат "чч:мм" для времени с часами и минутами
				if (time.Hour > 0)
					return time.ToString("hh':'mm");

				// Формат "мм" для времени только с минутами
				return time.ToString("mm");
			}

			return string.Empty;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is string text)
			{
				// Парсинг времени с часами и минутами
				if (text.Contains(":"))
				{
					if (TimeOnly.TryParse(text, out TimeOnly time))
					{
						return time;
					}
				}
				// Парсинг времени только с минутами
				else
				{
					if (int.TryParse(text, out int minutes))
					{
						return new TimeOnly(0, minutes);
					}
				}
			}

			return TimeOnly.MinValue;
		}
	}
}
