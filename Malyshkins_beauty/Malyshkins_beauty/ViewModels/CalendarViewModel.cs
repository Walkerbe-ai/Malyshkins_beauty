using DevExpress.Mvvm;
using Malyshkins_beauty.Services;
using Malyshkins_beauty.Views;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;
using System;

namespace Malyshkins_beauty.ViewModels
{
    public class CalendarViewModel : BindableBase, INotifyPropertyChanged
	{
		private TimerModels timer;
		private readonly PageService _pageService;
		private readonly ProductService _productService;
        public bool IsEnabledProfile { get; set; } = false;
        public string FullName { get; set; } = UserSetting.Default.Name == string.Empty ? "Гость" : $"{UserSetting.Default.Surname} {UserSetting.Default.Name}";
        public DateTime DisplayDateStart { get; set; }
		private DateTime _currentDate;
		public DateTime CurrentDate
		{
			get { return _currentDate; }
			set { _currentDate = value; }
		}

		public DateTime DisplayDateEnd { get; set; }
		private DateTime _selectedDate { get; set; } = /*DateOnly.FromDateTime(*/DateTime.Now.Date;
		public DateTime SelectDate 
		{
			get { return _selectedDate; }
			set
			{
				_selectedDate = value;
				OnPropertyChanged(nameof(SelectDate));
				Update();

			}

		}

		public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public static ObservableCollection<TimeModels> Buttons { get; set; } = new ObservableCollection<TimeModels>();
        public CalendarViewModel(PageService pageService, ProductService productService)
        {
            _pageService = pageService;
			_productService = productService;
			DisplayDateStart = DateTime.Now;
			DisplayDateEnd = DateTime.Today.AddDays(31);
			Update();
			var interval = TimeSpan.FromSeconds(1);
			timer = new TimerModels(interval);
			timer.Tick += Timer_Tick;
            if (FullName != "Гость")
                IsEnabledProfile = true;


        }
		private void Timer_Tick(object sender, EventArgs e)
		{
			Update();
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
                hour = 23;
            }

            return new TimeOnly(hour, minute);
        }
        private async void Update()
		{
            TimeOnly duration = new TimeOnly();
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
                duration = AddTime(duration, TimeOnly.Parse(i.TimeService));
            }
            var kl = _productService.GetOrders().Where(p => p.DataOrder == _selectedDate).ToList();
			DateTime timeContent = DateTime.Now;
			timeContent.AddHours(21);
			if (_selectedDate == DateTime.Now.Date)
			{
				Buttons.Clear();
				int hour = timeContent.Hour;
				int minute = timeContent.Minute;
				if (minute == 0)
					minute = 0;
				if (minute < 15)
					minute = 15;
				if (minute < 30 && minute > 15)
					minute = 30;
				if (minute < 45 && minute > 30)
					minute = 45;
				if (minute > 45)
				{
					minute = 0;
					hour++;
				}
				for (int row = 0; row < 16; row++)
				{
					for (int column = 0; column < 3; column++)
					{
						if (minute == 0 && hour <= 20)
						{
							Buttons.Add(new TimeModels(new TimeOnly(hour, minute).ToString(), row, column, true));
						}
						if (minute == 15 && hour <= 20)
						{
							Buttons.Add(new TimeModels(new TimeOnly(hour, minute).ToString(), row, column, true));
						}
						if (minute == 30 && hour <= 20)
						{
							Buttons.Add(new TimeModels(new TimeOnly(hour, minute).ToString(), row, column, true));
						}
						if (minute == 45 && hour <= 20)
						{
							Buttons.Add(new TimeModels(new TimeOnly(hour, minute).ToString(), row, column, true));
						}

						if (minute == 60 && hour < 20)
						{
							minute = 0;
							hour++;
							Buttons.Add(new TimeModels(new TimeOnly(hour, minute).ToString(), row, column, true));

						}
						minute += 15;
					}
				}
			}
			else
			{
				Buttons.Clear();
				int hour = 9;
				int minute = 0;
				for (int row = 0; row < 16; row++)
				{
					for (int column = 0; column < 3; column++)
					{
						if (minute == 0 && hour <= 20)
						{
							Buttons.Add(new TimeModels(new TimeOnly(hour, minute).ToString(), row, column, true));
						}
						if (minute == 15 && hour <= 20)
						{
							Buttons.Add(new TimeModels(new TimeOnly(hour, minute).ToString(), row, column, true));
						}
						if (minute == 30 && hour <= 20)
						{
							Buttons.Add(new TimeModels(new TimeOnly(hour, minute).ToString(), row, column, true));
						}
						if (minute == 45 && hour <= 20)
						{
							Buttons.Add(new TimeModels(new TimeOnly(hour, minute).ToString(), row, column, true));
						}
						if (minute == 60 && hour <= 20)
						{
							minute = 0;
							hour++;
							Buttons.Add(new TimeModels(new TimeOnly(hour, minute).ToString(), row, column, true));
						}
						minute += 15;
					}
				}
			}
			foreach (var truefalse in Buttons)
			{
				foreach (var time in kl)
				{
					if ((time.FinalTimeOrder >= TimeOnly.Parse(truefalse.Content)
						&& TimeOnly.Parse(truefalse.Content) >= time.StartTimeOrder
						&& time.IdEmployee == Global.Employees[0].ID) || AddTime(TimeOnly.Parse(truefalse.Content), duration) > new TimeOnly(21,0))
					{
						truefalse.IsEnabled = false;
						truefalse.Opacity = 0.3;
					}

				}
			}
			
		}
		public DelegateCommand SelectCommand => new(() =>
		{
			Global.Dates.Insert(0,new TimeDate
            {
                Date = _selectedDate,
            });
			if (Global.Dates.Count != 0 && Global.Times.Count != 0)
				_pageService.ChangePage(new Record());
			else MessageBox.Show((Global.Dates.Count, Global.Times.Count).ToString());
		});
        public DelegateCommand SignOutCommand => new(() =>
        {
            UserSetting.Default.Surname = string.Empty;
            UserSetting.Default.Name = string.Empty;
            UserSetting.Default.NumberPhone = string.Empty;
            UserSetting.Default.Email = string.Empty;
            UserSetting.Default.Role = 0;
            UserSetting.Default.Login = string.Empty;
            UserSetting.Default.Password = string.Empty;
            Global.CurrentCart.Clear();
			Global.Employees.Clear();
			Global.Dates.Clear();
			Global.Times.Clear();
            _pageService.ChangePage(new Login());
        });
        public DelegateCommand CancelCommand => new(() =>
		{
			//Global.Employees.Clear();
			//Global.CurrentCart.Clear();
			//Global.Dates.Clear();
			//Global.Times.Clear();
			_pageService.ChangePage(new Employee());

		});
		public DelegateCommand ProfileCommand => new(() => _pageService.ChangePage(new Profile()));



	}
}
