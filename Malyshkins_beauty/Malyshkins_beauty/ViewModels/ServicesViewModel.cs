namespace Malyshkins_beauty.ViewModels
{
    public class ServicesViewModel : BindableBase
	{
		private readonly PageService _pageService;
		private readonly ProductService _productService;
		public ObservableCollection<Service> Services { get; set; }
        public bool IsEnabledProfile { get; set; } = false;
        public string FullName { get; set; } = UserSetting.Default.Name == string.Empty ? "Гость" : $"{UserSetting.Default.Surname} {UserSetting.Default.Name}";
		


        public ObservableCollection<Buttons> ButtonsManikur { get; set; } = new ObservableCollection<Buttons>();
        public ObservableCollection<Buttons> ButtonsPedikur { get; set; } = new ObservableCollection<Buttons>();

        public async void Update()
        {
            var kl = _productService.GetServices();
            
            foreach (var i in kl)
            {
                if (i.TimeService?.Hour == 0)
                {
                    if (i.IdCategory == 1)
                    {
                        if (i.DescriptionService == null)
                        {
                            ButtonsManikur.Add(new Buttons(i.NameService, Brushes.Transparent, i.CostService, i.DescriptionService, Visibility.Collapsed, i.TimeService?.ToString("m мин."),i.IdService));
                        }
                        else ButtonsManikur.Add(new Buttons(i.NameService, Brushes.Transparent, i.CostService, i.DescriptionService, Visibility.Visible, i.TimeService?.ToString("m мин."), i.IdService));

                    }
                    else
                    {
                        if (i.DescriptionService == null)
                        {
                            ButtonsPedikur.Add(new Buttons(i.NameService, Brushes.Transparent, i.CostService, i.DescriptionService, Visibility.Collapsed, i.TimeService?.ToString("m мин."), i.IdService));
                        }
                        else ButtonsPedikur.Add(new Buttons(i.NameService, Brushes.Transparent, i.CostService, i.DescriptionService, Visibility.Visible, i.TimeService?.ToString("m мин."), i.IdService));
                    }

                }
                else if (i.TimeService?.Minute == 0)
                {
                    if (i.IdCategory == 1)
                    {
                        if (i.DescriptionService == null)
                        {
                            ButtonsManikur.Add(new Buttons(i.NameService, Brushes.Transparent, i.CostService, i.DescriptionService, Visibility.Collapsed, i.TimeService?.ToString("H ч."), i.IdService));
                        }
                        else ButtonsManikur.Add(new Buttons(i.NameService, Brushes.Transparent, i.CostService, i.DescriptionService, Visibility.Visible, i.TimeService?.ToString("H ч."), i.IdService));

                    }
                    else
                    {
                        if (i.DescriptionService == null)
                        {
                            ButtonsPedikur.Add(new Buttons(i.NameService, Brushes.Transparent, i.CostService, i.DescriptionService, Visibility.Collapsed, i.TimeService?.ToString("H ч."), i.IdService));
                        }
                        else ButtonsPedikur.Add(new Buttons(i.NameService, Brushes.Transparent, i.CostService, i.DescriptionService, Visibility.Visible, i.TimeService?.ToString("H ч."), i.IdService));
                    }

                }
                else
                {
                    if (i.IdCategory == 1)
                    {
                        if (i.DescriptionService == null)
                        {
                            ButtonsManikur.Add(new Buttons(i.NameService, Brushes.Transparent, i.CostService, i.DescriptionService, Visibility.Collapsed, i.TimeService?.ToString("H ч. m мин."), i.IdService));
                        }
                        else ButtonsManikur.Add(new Buttons(i.NameService, Brushes.Transparent, i.CostService, i.DescriptionService, Visibility.Visible, i.TimeService?.ToString("H ч. m мин."), i.IdService));

                    }
                    else
                    {
                        if (i.DescriptionService == null)
                        {
                            ButtonsPedikur.Add(new Buttons(i.NameService, Brushes.Transparent, i.CostService, i.DescriptionService, Visibility.Collapsed, i.TimeService?.ToString("H ч. m мин."), i.IdService));
                        }
                        else ButtonsPedikur.Add(new Buttons(i.NameService, Brushes.Transparent, i.CostService, i.DescriptionService, Visibility.Visible, i.TimeService?.ToString("H ч. m мин."), i.IdService));
                    }
                }
            }
            if (Global.CurrentCart.Count != 0)
            {
                foreach (var i in Global.CurrentCart)
                {
                    foreach (var j in ButtonsManikur)
                    {
                        foreach (var k in ButtonsPedikur)
                        {
                            if (i.NameService == j.Content)
                                j.Color = Brushes.Linen;
                            else if(i.NameService == k.Content)
                                k.Color = Brushes.Linen;
                        }
                        

                    }
                }
            }
        }
        public ServicesViewModel(PageService pageService, ProductService productService)
        {
            _pageService = pageService;
            _productService = productService;
            Update();
            if (FullName != "Гость")
                IsEnabledProfile = true;
		}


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
			_pageService.ChangePage(new Login());
		});
        public DelegateCommand SelectCommand => new(() =>
        {
            if (Global.CurrentCart.Count != 0)
                _pageService.ChangePage(new Employee());
        });
        public DelegateCommand ProfileCommand => new(() => _pageService.ChangePage(new Profile()));
		public DelegateCommand HistoryCommand => new(() => _pageService.ChangePage(new History()));


		public DelegateCommand CancelCommand => new(() =>
        {
            UserSetting.Default.Surname = string.Empty;
            UserSetting.Default.Name = string.Empty;
            UserSetting.Default.NumberPhone = string.Empty;
            UserSetting.Default.Email = string.Empty;
            UserSetting.Default.Role = 0;
            UserSetting.Default.Login = string.Empty;
            UserSetting.Default.Password = string.Empty;
            if (FullName == "Гость")
            {
                Global.CurrentCart.Clear();
                _pageService.ChangePage(new Authorization());
            }
            else
            {
                Global.CurrentCart.Clear();
                _pageService.ChangePage(new Login());
            }
        });
    }
}
