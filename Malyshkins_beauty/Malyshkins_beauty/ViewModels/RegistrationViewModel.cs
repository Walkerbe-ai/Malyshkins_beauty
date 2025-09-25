namespace Malyshkins_beauty.ViewModels
{
    public class RegistrationViewModel : BindableBase
    {
        private readonly PageService _pageService;
        private readonly UserService _userService;
        public string UserName { get; set; }
        public string UserSurname { get; set; }
        public string UserLogin { get; set; }
        public string UserPassword { get; set; }
        public string NumberPhone { get; set; } = "7";
        public string Email { get; set; }
        public string ErrorMessageSurname { get; set; } = "Обязательное поле";
        public string ErrorMessageName { get; set; } = "Обязательное поле";
        public string ErrorMessageLogin { get; set; } = "Обязательное поле";
        public string ErrorMessagePassword { get; set; } = "Обязательное поле";
        public string ErrorMessageNumber { get; set; } = "Обязательное поле";
        public string ErrorMessageEmail { get; set; } = "Обязательное поле";
        private List<string> _userLogin { get; set; } = new();
        public List<string> Email_list { get; set; } = new() { "@mail.ru", "@yandex.ru", "@gmail.com", "@bk.ru", "@outlook.com" };
        public RegistrationViewModel(PageService pageService, UserService userService)
        {
            _pageService = pageService;
            _userService = userService;
            Task.Run(async () => _userLogin = await _userService.GetAllUserLogin());
        }
        public AsyncCommand SignUpCommand => new(async () =>
        {
            await _userService.AddNewUser(UserName, UserSurname, UserLogin, UserPassword, NumberPhone, Email);
            _pageService.ChangePage(new Login());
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
            else if (_userLogin.Contains(UserLogin))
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
        public DelegateCommand CancelCommand => new(() => _pageService.ChangePage(new Authorization()));


	}
}
