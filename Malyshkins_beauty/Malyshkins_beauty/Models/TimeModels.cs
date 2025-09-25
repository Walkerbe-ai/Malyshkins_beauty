using Malyshkins_beauty.Services;

namespace Malyshkins_beauty.Models
{
    public class TimeModels : BindableBase
    {
        //public string Data { get; set; }
        //public string Time { get; set; }
        public string Content { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public bool IsEnabled { get; set; }
        public double Opacity { get; set; }
        public TimeModels(string content, int row, int column, bool isEnabled,  double opacity = 1)
        {
            Content = content;
            Row = row;
            Column = column;
            IsEnabled = isEnabled;
            Opacity = opacity;
        }
		public static TimeOnly AddTime(TimeOnly time1, TimeOnly time2)
		{
			int hour = time1.Hour + time2.Hour;
			int minute = time1.Minute + time2.Minute;

			// проверка переполнения минут
			if (minute >= 60)
			{
				hour += 1;
				minute -= 60;
			}

			// проверка переполнения часов
			if (hour >= 24)
			{
				hour -= 24;
			}

			return new TimeOnly(hour, minute);
		}
		public DelegateCommand SelectCommand => new(() =>
		{
			//TimeOnly time1 = new TimeOnly(12, 30);
			//TimeOnly time2 = new TimeOnly(3, 15);
			//TimeOnly sum = AddTime(time1, time2);
			TimeOnly time = new TimeOnly();
			foreach (var i in Global.CurrentCart)
            {
				if (i.TimeService.Contains("ч.") && i.TimeService.Contains("мин."))
				{
					Regex regex = new Regex(@"(\d+) ч. (\d+) мин\.");
					Match match = regex.Match(i.TimeService);
					int hours = int.Parse(match.Groups[1].Value);
					int minutes = int.Parse(match.Groups[2].Value);
					i.TimeService = new TimeOnly(hours, minutes, 0).ToString();
				}
				else if (i.TimeService.Contains("ч."))
				{
					Regex regex = new Regex(@"(\d+) ч\.");
					Match match = regex.Match(i.TimeService);
					int hours = int.Parse(match.Groups[1].Value);
					i.TimeService = new TimeOnly(hours, 0, 0).ToString();
				}
				else if (i.TimeService.Contains("мин."))
				{
					Regex regex = new Regex(@"(\d+) мин\.");
					Match match = regex.Match(i.TimeService);
					int minute = int.Parse(match.Groups[1].Value);
					i.TimeService = new TimeOnly(0, minute, 0).ToString();
				}
				time = AddTime(time, TimeOnly.Parse(i.TimeService));
            }
			Global.Times.Insert(0,new Time
			{
				TimeStart = TimeOnly.Parse(Content),
				TimeDuration = time,
				TimeFinal = AddTime(TimeOnly.Parse(Content),time)
			});
            
		});
		
	}
}
