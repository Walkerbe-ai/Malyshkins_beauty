using DevExpress.Mvvm.Native;
using Malyshkins_beauty.Services;
using Org.BouncyCastle.Bcpg;

namespace Malyshkins_beauty.ViewModels
{
    public class AdminPanelViewModel : BindableBase
    {
        private readonly PageService _pageService;
		private readonly UserService _userService;
        private readonly ProductService _productService;
        private readonly DocumentService _documentService;
        public List<User> Employee { get; set; }
        public List<Service> Services { get; set; }
		public List<Order> Orders { get; set; }
        public string ErrorMessageSurname { get; set; } = "Обязательное поле";
        public string ErrorMessageName { get; set; } = "Обязательное поле";
        public string ErrorMessageLogin { get; set; } = "Обязательное поле";
        public string ErrorMessagePassword { get; set; } = "Обязательное поле";
        public string ErrorMessageNumber { get; set; } = "Обязательное поле";
        public string ErrorMessageEmail { get; set; } = "Обязательное поле";

		public string ErrorMessageServiceName { get; set; } = "Обязательное поле";
		public string ErrorMessageServiceCost { get; set; } = "Обязательное поле";
		public string ErrorMessageServiceCategory { get; set; } = "Обязательное поле";
		public string ErrorMessageServiceTime { get; set; } = "Обязательное поле";
		private List<string> _userLogin { get; set; } = new();
		private List<string> _service { get; set; } = new();
		public List<string> Email_list { get; set; } = new() { "@mail.ru", "@yandex.ru", "@gmail.com", "@bk.ru", "@outlook.com" };
        public List<CategoryService> categories { get; set; }
        public List<Statusorder> Statusorder { get; set; }
        public List<CatalogService> catalog{ get; set; }
        public List<string> Days { get; set; } = new() { "За текущий день", "За неделю", "За месяц", "За год" };
        public AdminPanelViewModel(PageService pageService, UserService userService, ProductService productService, DocumentService documentService)
        {
            _pageService = pageService;
			_userService = userService;
            _productService = productService;
            _documentService = documentService;
            Task.Run(async () =>
            { 
                _userLogin = await _userService.GetAllUserLogin();
                _service = await _productService.GetAllServiceName();
            });
			
			var kl = _userService.GetEmpl();
            Employee = kl;
            var service = _productService.GetServices();
            Services = service;
            var category = _productService.GetCategory();
            categories = category;
            var orders = _productService.GetOrders();
            Orders = orders;
            var statusorder = _productService.GetStatusOrder();
            Statusorder = statusorder;
            if (FullName != "Гость")
				IsEnabledProfile = true;

		}

		#region Employees

		public User SelectedEmployees { get; set; }

		// Редактирование
		public bool IsDialogEditEmployeesOpen { get; set; } = false;
		public string EditEmployeeSurname { get; set; }
        public string EditEmployeeName { get; set; }
        public string EditEmployeeLogin { get; set; }
        public string EditEmployeePassword { get; set; }
        public string EditEmployeeNumber { get; set; }
        public string EditEmployeeEmail { get; set; }

        public DelegateCommand EditEmployeeCommand => new(() =>
		{
            
            if (SelectedEmployees == null)
				return;
            EditEmployeeSurname = SelectedEmployees.Surname;
            EditEmployeeName = SelectedEmployees.Name;
            EditEmployeeLogin = SelectedEmployees.Login;
            EditEmployeePassword = SelectedEmployees.Password;
            EditEmployeeNumber = SelectedEmployees.NumberPhone;
            EditEmployeeEmail = SelectedEmployees.Email;
            IsDialogEditEmployeesOpen = true;
		});

        public AsyncCommand SaveCurrentEmployeeCommand => new(async () =>
        {
            var item = Employee.First(i => i.IdUser == SelectedEmployees.IdUser);
            var index = Employee.IndexOf(item);
            item.Surname = EditEmployeeSurname;
            item.Name = EditEmployeeName;
            item.Login = EditEmployeeLogin;
            item.Password = EditEmployeePassword;
            item.NumberPhone = EditEmployeeNumber;
            item.Email = EditEmployeeEmail;
            Employee.RemoveAt(index);
            Employee.Insert(index, item);
            await _userService.SaveChangesAsync();
            IsDialogEditEmployeesOpen = false;
        }, bool () =>
        {
            if (string.IsNullOrWhiteSpace(EditEmployeeSurname)
                || string.IsNullOrWhiteSpace(EditEmployeeName)
                || string.IsNullOrWhiteSpace(EditEmployeeLogin)
                || string.IsNullOrWhiteSpace(EditEmployeePassword)
                || string.IsNullOrWhiteSpace(EditEmployeeNumber)
                || string.IsNullOrWhiteSpace(EditEmployeeEmail))
            {
                ErrorMessageSurname = "Обязательное поле";
                ErrorMessageName = "Обязательное поле";
                ErrorMessageLogin = "Обязательное поле";
                ErrorMessagePassword = "Обязательное поле";
                ErrorMessageNumber = "Обязательное поле";
                ErrorMessageEmail = "Обязательное поле";
            }
            else if (EditEmployeeLogin.Length < 6)
                ErrorMessageLogin = "Слишком короткий логин";
            else if (_userLogin.Contains(EditEmployeeLogin))
                ErrorMessageLogin = "Логин занят";
            else if (EditEmployeeNumber[0] != '7')
            {
                ErrorMessageNumber = "Номер должен начинаться с 7";
            }
            else if (EditEmployeeNumber.Length != 11)
            {
                ErrorMessageNumber = "Неверный формат номера телефона";
            }
            else if (!Email_list.Any(s => EditEmployeeEmail.Contains(s)))
                ErrorMessageEmail = "Неверный формат почты";
            else if (!Char.IsUpper(EditEmployeeSurname[0]))
                ErrorMessageSurname = "Фамилия должна начинаться с большой буквы";
            else if (EditEmployeeSurname.Where(char.IsUpper).Count(c => c != 'X') > 1)
                ErrorMessageSurname = "Фамилия может иметь только одну заглавную букву";
            else if (!Char.IsUpper(EditEmployeeName[0]))
                ErrorMessageName = "Имя должно начинаться с большой буквы";
            else if (EditEmployeeName.Where(char.IsUpper).Count(c => c != 'X') > 1)
                ErrorMessageName = "Имя может иметь только одну заглавную букву";
            else
            {
                ErrorMessageSurname = string.Empty;
                ErrorMessageName = string.Empty;
                ErrorMessageLogin = string.Empty;
                ErrorMessagePassword = string.Empty;
                ErrorMessageNumber = string.Empty;
                ErrorMessageEmail = string.Empty;
            }
            return ErrorMessageSurname == string.Empty;
        });

        // Добавление

        public bool IsDialogAddEmployeesOpen { get; set; } = false;
        public string AddEmployeeSurname { get; set; }
        public string AddEmployeeName { get; set; }
        public string AddEmployeeLogin { get; set; }
        public string AddEmployeePassword { get; set; }
        public string AddEmployeeNumber { get; set; }
        public string AddEmployeeEmail { get; set; }

        public AsyncCommand AddCurrentEmployeeCommand => new(async () =>
        {
            await _userService.AddNewEmployee(AddEmployeeSurname, AddEmployeeName, AddEmployeeLogin, AddEmployeePassword, AddEmployeeNumber, AddEmployeeEmail);
            var kl = _userService.GetEmpl();
            Employee = kl;
            IsDialogAddEmployeesOpen = false;
        }, bool () =>
        {
            if (string.IsNullOrWhiteSpace(AddEmployeeSurname)
                || string.IsNullOrWhiteSpace(AddEmployeeName)
                || string.IsNullOrWhiteSpace(AddEmployeeLogin)
                || string.IsNullOrWhiteSpace(AddEmployeePassword)
                || string.IsNullOrWhiteSpace(AddEmployeeNumber)
                || string.IsNullOrWhiteSpace(AddEmployeeEmail))
            {
                ErrorMessageSurname = "Обязательное поле";
                ErrorMessageName = "Обязательное поле";
                ErrorMessageLogin = "Обязательное поле";
                ErrorMessagePassword = "Обязательное поле";
                ErrorMessageNumber = "Обязательное поле";
                ErrorMessageEmail = "Обязательное поле";
            }
            else if (AddEmployeeLogin.Length < 6)
                ErrorMessageLogin = "Слишком короткий логин";
            else if (_userLogin.Contains(AddEmployeeLogin))
                ErrorMessageLogin = "Логин занят";
            else if (AddEmployeeNumber[0] != '7')
            {
                ErrorMessageNumber = "Номер должен начинаться с 7";
            }
            else if (AddEmployeeNumber.Length != 11)
            {
                ErrorMessageNumber = "Неверный формат номера телефона";
            }
            else if (!Email_list.Any(s => AddEmployeeEmail.Contains(s)))
                ErrorMessageEmail = "Неверный формат почты";
            else if (!Char.IsUpper(AddEmployeeSurname[0]))
                ErrorMessageSurname = "Фамилия должна начинаться с большой буквы";
            else if (AddEmployeeSurname.Where(char.IsUpper).Count(c => c != 'X') > 1)
                ErrorMessageSurname = "Фамилия может иметь только одну заглавную букву";
            else if (!Char.IsUpper(AddEmployeeName[0]))
                ErrorMessageName = "Имя должно начинаться с большой буквы";
            else if (AddEmployeeName.Where(char.IsUpper).Count(c => c != 'X') > 1)
                ErrorMessageName = "Имя может иметь только одну заглавную букву";
            else
            {
                ErrorMessageSurname = string.Empty;
                ErrorMessageName = string.Empty;
                ErrorMessageLogin = string.Empty;
                ErrorMessagePassword = string.Empty;
                ErrorMessageNumber = string.Empty;
                ErrorMessageEmail = string.Empty;
            }
            return true; 
        });

		// Удаление 

		public AsyncCommand RemoveEmployeeCommand => new(async() =>
		{
			var item = Employee.First(i => i.IdUser == SelectedEmployees.IdUser);
			var index = Employee.IndexOf(item);
			item.Role = 5;
			Employee.RemoveAt(index);
			Employee.Insert(index, item);
			await _userService.SaveChangesAsync();
			var kl = _userService.GetEmpl();
			Employee = kl;
			IsDialogEditEmployeesOpen = false;
		});

		#endregion

		#region Services

		public Service SelectedService { get; set; }

        // Редактирование
        public bool IsDialogEditServiceOpen { get; set; } = false;
        public string EditNameService { get; set; }
        public int? EditCostService { get; set; }
        public CategoryService EditIdCategory { get; set; }
        public string EditDescriptionService { get; set; }
        public string? EditTimeService{ get; set; }
		public bool IsEnabledProfile { get; set; } = false;
		public string FullName { get; set; } = UserSetting.Default.Name == string.Empty ? "Гость" : $"{UserSetting.Default.Surname} {UserSetting.Default.Name}";


		public DelegateCommand EditServiceCommand => new(() =>
        {

            if (SelectedService == null)
                return;
            EditNameService = SelectedService.NameService;
            EditCostService = SelectedService.CostService;
            EditIdCategory = SelectedService.IdCategoryNavigation;
			EditDescriptionService = SelectedService.DescriptionService;
            EditTimeService = SelectedService.TimeService.ToString();
			IsDialogEditServiceOpen = true;
        });

        public AsyncCommand SaveCurrentServiceCommand => new(async () =>
        {
            var item = Services.First(i => i.IdService == SelectedService.IdService);
            var index = Services.IndexOf(item);
            item.NameService = EditNameService;
            item.CostService = EditCostService;
            item.IdCategory = EditIdCategory.IdCategory;
            item.DescriptionService = EditDescriptionService;
            item.TimeService = TimeOnly.Parse(EditTimeService);
            Services.RemoveAt(index);
            Services.Insert(index, item);
            await _productService.SaveChangesAsync();
            IsDialogEditServiceOpen = false;
        }, bool () =>
        {
            if (string.IsNullOrWhiteSpace(EditNameService)
                || string.IsNullOrWhiteSpace(EditCostService.ToString())
                || string.IsNullOrWhiteSpace(EditIdCategory.ToString())
                || string.IsNullOrWhiteSpace(EditTimeService.ToString()))
            {
                ErrorMessageServiceName = "Обязательное поле";
                ErrorMessageServiceCost = "Обязательное поле";
                ErrorMessageServiceCategory = "Обязательное поле";
                ErrorMessageServiceTime = "Обязательное поле";
            }
            else if (_service.Contains(EditNameService))
                ErrorMessageLogin = "Услуга с таким названием уже существует";
            else if (!EditTimeService.ToString().Contains(":"))
                ErrorMessageServiceTime = "Неверный формат времени";
            else
            {
				ErrorMessageServiceName = string.Empty;
				ErrorMessageServiceCost = string.Empty;
				ErrorMessageServiceCategory = string.Empty;
				ErrorMessageServiceTime = string.Empty;

            }
            return ErrorMessageServiceName == string.Empty;
        });

        // Добавление

        public bool IsDialogAddServiceOpen { get; set; } = false;
		public string AddNameService { get; set; }
		public int AddCostService { get; set; }
		public CategoryService AddIdCategory { get; set; }
		public string AddDescriptionService { get; set; }
		public string AddTimeService { get; set; }

		public AsyncCommand AddCurrentServiceCommand => new(async () =>
        {
            await _productService.AddNewService(AddNameService, AddCostService, AddIdCategory.IdCategory, AddDescriptionService,TimeOnly.Parse(AddTimeService));
            var kl = _productService.GetServices();
            Services = kl;
            IsDialogAddEmployeesOpen = false;
        }, bool () =>
        {
			if (string.IsNullOrWhiteSpace(AddNameService)
				|| string.IsNullOrWhiteSpace(AddCostService.ToString())
                || AddIdCategory == null
                || string.IsNullOrWhiteSpace(AddTimeService.ToString()))
			{
				ErrorMessageServiceName = "Обязательное поле";
				ErrorMessageServiceCost = "Обязательное поле";
				ErrorMessageServiceCategory = "Обязательное поле";
				ErrorMessageServiceTime = "Обязательное поле";
			}
			else if (_service.Contains(AddNameService))
				ErrorMessageLogin = "Услуга с таким названием уже существует";
			else if (!AddTimeService.ToString().Contains(":"))
				ErrorMessageServiceTime = "Неверный формат времени";
			else
			{
				ErrorMessageServiceName = string.Empty;
				ErrorMessageServiceCost = string.Empty;
				ErrorMessageServiceCategory = string.Empty;
				ErrorMessageServiceTime = string.Empty;
			}
			return true;
		});

		// Удаление

		public AsyncCommand RemoveServiceCommand => new(async () =>
		{
			var item = Services.First(i => i.IdService == SelectedService.IdService);
			var index = Services.IndexOf(item);
			

			Services.Remove(await _productService.RemoveServiceAsync(item));
			await _productService.SaveChangesAsync();
			var kl = _productService.GetServices();
			Services = kl;
			IsDialogEditServiceOpen = false;
		});
		#endregion

		#region Orders

		public Order SelectedOrders { get; set; }

		// Редактирование
		public bool IsDialogEditOrdersOpen { get; set; } = false;
		public string EditOrderNameClient { get; set; }
		public string EditOrderNumberPhone { get; set; }
		public User EditOrderIdEmployee { get; set; }
		public DateTime? EditOrderDataOrder { get; set; }
		public TimeOnly? EditOrderStartTimeOrder { get; set; }
		public Statusorder EditOrderIdStatus { get; set; }
		public TimeOnly? EditOrderFinalTimeOrder { get; set; }
		public string EditOrderEmail { get; set; }


		public DelegateCommand EditOrderCommand => new(() =>
		{

			if (SelectedOrders == null)
				return;
			EditOrderNameClient = SelectedOrders.NameClient;
			EditOrderNumberPhone = SelectedOrders.NumberPhone;
			EditOrderIdEmployee = SelectedOrders.IdEmployeeNavigation;
			EditOrderDataOrder = SelectedOrders.DataOrder;
			EditOrderStartTimeOrder = SelectedOrders.StartTimeOrder;
            EditOrderIdStatus = SelectedOrders.IdStatusNavigation;
			EditOrderFinalTimeOrder = SelectedOrders.FinalTimeOrder;
			EditOrderEmail = SelectedOrders.Email;
			IsDialogEditOrdersOpen = true;
		});

		public AsyncCommand SaveCurrentOrderCommand => new(async () =>
        {
            var item = Orders.First(i => i.IdOrders == SelectedOrders.IdOrders);
            var index = Orders.IndexOf(item);
            item.IdStatus = EditOrderIdStatus.IdStatusOrder;
            Orders.RemoveAt(index);
            Orders.Insert(index, item);
            await _productService.SaveChangesAsync();
            var orders = _productService.GetOrders();
            Orders = orders;
            IsDialogEditOrdersOpen = false;

         
        });

        #endregion

        #region Report
        public bool IsDialogReportOpen { get; set; } = false;
        public string SelectPeriod { get; set; } 
        public DelegateCommand ReportCreateCommand => new(async () =>
        {
            var orders =  _productService.GetCatalogService();
            catalog = orders;
            
            await _documentService.GetRevenue(catalog, SelectPeriod);
            IsDialogReportOpen = false;
        });

        public DelegateCommand ReportCommand => new(() =>
        {
            IsDialogReportOpen = true;
        });

        public bool IsDialogReportEmployeeOpen { get; set; } = false;
        public string SelectPeriod1 { get; set; }
        public User SelectEmployee { get; set; }
        public DelegateCommand ReportEmployeeCreateCommand => new(async () =>
        {
            var orders = _productService.GetCatalogService();
            catalog = orders;
            await _documentService.GetRevenue1(catalog, SelectPeriod1, SelectEmployee);
            IsDialogReportEmployeeOpen = false;
        });

        public DelegateCommand ReportEmployeeCommand => new(() =>
        {
            IsDialogReportEmployeeOpen = true;
        });
        #endregion

        public DelegateCommand SelectCommand => new(() =>
        {
            IsDialogAddEmployeesOpen = true;
        });
		public DelegateCommand Select1Command => new(() =>
		{
			IsDialogAddServiceOpen = true;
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
			_pageService.ChangePage(new Login());
		});
		public DelegateCommand CancelCommand => new(() =>
        {
            UserSetting.Default.Surname = string.Empty;
            UserSetting.Default.Name = string.Empty;
            UserSetting.Default.NumberPhone = string.Empty;
            UserSetting.Default.Email = string.Empty;
            UserSetting.Default.Role = 0;
            UserSetting.Default.Login = string.Empty;
            UserSetting.Default.Password = string.Empty;
            _pageService.ChangePage(new Login());
        });

    }
}
