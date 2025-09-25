namespace Malyshkins_beauty.Assets.Converters
{
    public class FormatPhoneNumberConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string phoneNumber = value as string;

            if (!string.IsNullOrEmpty(phoneNumber))
            {
                string pattern = @"(\d{1})(\d{3})(\d{3})(\d{2})(\d{2})";
                phoneNumber = Regex.Replace(phoneNumber, pattern, "+$1 ($2) $3-$4-$5");
                
            }

            return phoneNumber;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            
            string phoneNumber = value as string;

            if (!string.IsNullOrEmpty(phoneNumber))
            {
                
                phoneNumber = new string(phoneNumber.Where(char.IsDigit).ToArray());
               
            }
			return phoneNumber;
        }
    }
}
