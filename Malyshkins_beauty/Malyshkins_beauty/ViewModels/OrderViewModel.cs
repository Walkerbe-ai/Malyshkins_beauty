namespace Malyshkins_beauty.ViewModels
{
    public class OrderViewModel : BindableBase, INotifyPropertyChanged
    {
        private readonly PageService _pageService;
		private readonly UserService _userService;
		private readonly ProductService _productService;
		public string ErrorMessageName { get; set; } = "Обязательное поле";
		public string ErrorMessageNumber { get; set; } = "Обязательное поле";
        public string ErrorMessageEmail { get; set; } = "Обязательное поле";

        public string UserName { get; set; } = UserSetting.Default.Name == string.Empty ? "" : $"{UserSetting.Default.Name}";
		public string NumberPhone { get; set; } = UserSetting.Default.NumberPhone == string.Empty ? "7" : $"{UserSetting.Default.NumberPhone}";
		public string Email { get; set; } = UserSetting.Default.Email == string.Empty ? "" : $"{UserSetting.Default.Email}";
        public string EmployeeName { get; set; } =  $"{Global.Employees[0].Surname} {Global.Employees[0].Name}";
        public string Date { get; set; } = Global.Dates[0].Date.Date.ToString("d");
        public string Time { get; set; } = Global.Times[0].TimeStart.ToString();
		public string Duration { get; set; } = Global.Times[0].TimeDuration.ToString("H ч. m мин.");
		private string _nameService { get; set; }
        public List<string> Email_list { get; set; } = new() { "@mail.ru", "@yandex.ru", "@gmail.com", "@bk.ru", "@outlook.com" };
        public bool IsEnabledProfile { get; set; } = false;
        public string FullName { get; set; } = UserSetting.Default.Name == string.Empty ? "Гость" : $"{UserSetting.Default.Surname} {UserSetting.Default.Name}";

        public string NameService
        { 
            get{ return _nameService; } 
            set
            {
                _nameService = value;
                OnPropertyChanged(nameof(NameService));
            }  
        }

        public int? Cost
        {
            get { return _cost; }
            set 
            { 
                _cost = value;
                OnPropertyChanged(nameof(Cost));
            }
        }
        private int? _cost { get; set; } = 0;
		public event PropertyChangedEventHandler PropertyChanged;
		protected virtual void OnPropertyChanged(string propertyName)
		{
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}
		public OrderViewModel(PageService pageService,UserService userService, ProductService productService)
        {
            _pageService = pageService;
            _userService = userService;
			_productService = productService;
            foreach (var i in Global.CurrentCart)
            {
                NameService += i.NameService + "\n";
                Cost += i.CostService;
            }
            if (FullName != "Гость")
                IsEnabledProfile = true;
        }
		public AsyncCommand SelectCommand => new(async() =>
        {
            var orders = _productService.GetOrders();
			await _productService.AddNewOrder(UserName, NumberPhone, Global.Employees[0].ID, Global.Dates[0].Date.Date, Global.Times[0].TimeStart, Global.Times[0].TimeFinal,Email);
            foreach (var i in Global.CurrentCart)
            {
                await _productService.AddNewOrderCatalog(i.CostService, i.ID, orders.Count+1);
            }
            _pageService.ChangePage(new CompleteRecord());
		}, bool () =>
		{
			if (string.IsNullOrWhiteSpace(UserName)
			|| string.IsNullOrWhiteSpace(NumberPhone))
			{
				ErrorMessageName = "Обязательное поле";
				ErrorMessageNumber = "Обязательное поле";
                ErrorMessageEmail = "Обязательное поле";
            }
            else if (NumberPhone[0] != '7')
			{
				ErrorMessageNumber = "Номер должен начинаться с 7";
			}
			else if (NumberPhone.Length != 11)
			{
				ErrorMessageNumber = "Неверный формат номера телефона";
			}

			else if (!Char.IsUpper(UserName[0]))
				ErrorMessageName = "Имя должно начинаться с большой буквы";
			else if (UserName.Where(char.IsUpper).Count(c => c != 'X') > 1)
				ErrorMessageName = "Имя может иметь только одну заглавную букву";
            else if (!Email_list.Any(s => Email.Contains(s)))
                ErrorMessageEmail = "Неверный формат почты";
            else
			{
				ErrorMessageName = string.Empty;
				ErrorMessageNumber = string.Empty;
                ErrorMessageEmail = string.Empty;
            }
            return ErrorMessageName == string.Empty;
		});
		public DelegateCommand CancelCommand => new(() =>
		{
			//Global.Employees.Clear();
			//Global.CurrentCart.Clear();
			_pageService.ChangePage(new CalendarPage());

		});
        public DelegateCommand ProfileCommand => new(() => _pageService.ChangePage(new Profile()));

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

    }
}
