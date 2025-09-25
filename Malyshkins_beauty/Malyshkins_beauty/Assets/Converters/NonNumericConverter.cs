namespace Malyshkins_beauty.Assets.Converters
{
	public class NonNumericConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			// Не используется при привязке обратно
			return value;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is string text)
			{
				// Удалить цифры
				string nonNumericText = Regex.Replace(text, @"[\d]", "");
				return nonNumericText;
			}

			return null;
		}
	}
}
