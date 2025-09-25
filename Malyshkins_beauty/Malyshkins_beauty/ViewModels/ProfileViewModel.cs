namespace Malyshkins_beauty.ViewModels
{
	public class ProfileViewModel : BindableBase
	{
		private readonly PageService _pageService;
		private readonly UserService _userService;
		public string UserName { get; set; } = UserSetting.Default.Name;
		public string UserSurname { get; set; } = UserSetting.Default.Surname;
		public string UserLogin { get; set; } = UserSetting.Default.Login;
		public string UserPassword { get; set; } = UserSetting.Default.Password;
		public string NumberPhone { get; set; } = UserSetting.Default.NumberPhone;
		public string FullName { get; set; } = UserSetting.Default.Name == string.Empty ? "Гость" : $"{UserSetting.Default.Surname} {UserSetting.Default.Name}";

		public string Email { get; set; } = UserSetting.Default.Email;
		public string ErrorMessageSurname { get; set; } = "Обязательное поле";
		public string ErrorMessageName { get; set; } = "Обязательное поле";
		public string ErrorMessageLogin { get; set; } = "Обязательное поле";
		public string ErrorMessagePassword { get; set; } = "Обязательное поле";
		public string ErrorMessageNumber { get; set; } = "Обязательное поле";
		public string ErrorMessageEmail { get; set; } = "Обязательное поле";
		private List<string> _userLogin { get; set; } = new();
		public List<string> Email_list { get; set; } = new() { "@mail.ru", "@yandex.ru", "@gmail.com", "@bk.ru", "@outlook.com" };
		public ObservableCollection<User> Users { get; set; }

		public ProfileViewModel(PageService pageService, UserService userService)
		{
			_pageService = pageService;
			_userService = userService;
			Task.Run(async () => _userLogin = await _userService.GetAllUserLogin());
			Users = new ObservableCollection<User>(_userService.GetUsers());

		}
		public AsyncCommand SignUpCommand => new(async () =>
		{
			var item = Users.First(i => i.IdUser == UserSetting.Default.IdUser);
			var index = Users.IndexOf(item);
			item.Surname = UserSurname;
			item.Name = UserName;
			item.Login = UserLogin;
			item.Password = UserPassword;
			item.NumberPhone = NumberPhone;
			item.Email = Email;


			UserSetting.Default.Surname = UserSurname;
			UserSetting.Default.Name = UserName;
			UserSetting.Default.Login = UserLogin;
			UserSetting.Default.Password = UserPassword;
			UserSetting.Default.NumberPhone = NumberPhone;
			UserSetting.Default.Email = Email;



			Users.RemoveAt(index);
			Users.Insert(index, item);
			await _userService.SaveChangesAsync();
			_pageService.ChangePage(new CatalogServices());
		}, bool () =>
		{
			if (string.IsNullOrWhiteSpace(UserName)
			|| string.IsNullOrWhiteSpace(UserSurname)
			|| string.IsNullOrWhiteSpace(UserLogin)
			|| string.IsNullOrWhiteSpace(UserPassword)
			|| string.IsNullOrWhiteSpace(NumberPhone)
			|| string.IsNullOrWhiteSpace(Email))
			{
				ErrorMessageSurname = "Обязательное поле";
				ErrorMessageName = "Обязательное поле";
				ErrorMessageLogin = "Обязательное поле";
				ErrorMessagePassword = "Обязательное поле";
				ErrorMessageNumber = "Обязательное поле";
				ErrorMessageEmail = "Обязательное поле";
			}
			else if (UserLogin.Length < 6)
				ErrorMessageLogin = "Слишком короткий логин";
			else if (_userLogin.Contains(UserLogin) && UserSetting.Default.Login != UserLogin)
				ErrorMessageLogin = "Логин занят";
			else if (NumberPhone[0] != '7')
			{
				ErrorMessageNumber = "Номер должен начинаться с 7";
			}
			else if (NumberPhone.Length != 11)
			{
				ErrorMessageNumber = "Неверный формат номера телефона";
			}
			else if (!Email_list.Any(s => Email.Contains(s)))
				ErrorMessageEmail = "Неверный формат почты";
			else if (!Char.IsUpper(UserSurname[0]))
				ErrorMessageSurname = "Фамилия должна начинаться с большой буквы";
			else if (UserSurname.Where(char.IsUpper).Count(c => c != 'X') > 1)
				ErrorMessageSurname = "Фамилия может иметь только одну заглавную букву";
			else if (!Char.IsUpper(UserName[0]))
				ErrorMessageName = "Имя должно начинаться с большой буквы";
			else if (UserName.Where(char.IsUpper).Count(c => c != 'X') > 1)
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
		public DelegateCommand CancelCommand => new(() =>
		{ 
			if(FullName == "Гость")
				_pageService.ChangePage(new CatalogServices());
			else if (UserSetting.Default.Role == 1)
				_pageService.ChangePage(new AdminPanel());


			else _pageService.ChangePage(new CatalogServices());
		});
	}
}
