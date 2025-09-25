namespace Malyshkins_beauty.ViewModels
{
    public class LoginViewModel : BindableBase
    {
		private readonly UserService _userService;
		private readonly PageService _pageService;
		public string Username { get; set; }
		public string Password { get; set; }
		public string ErrorMessage { get; set; }
		public string ErrorMessageButton { get; set; }
		public LoginViewModel(PageService pageService, UserService userService)
        {
            _pageService = pageService;
			_userService = userService;
		}
		public DelegateCommand SignInCommand => new(async () =>
		{
			await Task.Run(async () =>
			{
				if (await _userService.AuthorizationAsync(Username, Password))
				{
					ErrorMessageButton = string.Empty;
					await Application.Current.Dispatcher.InvokeAsync(async () =>
					{
						if (UserSetting.Default.Role == 4)
							_pageService.ChangePage(new CatalogServices());
						else if(UserSetting.Default.Role == 2)
                            _pageService.ChangePage(new EmployeeProfile());
                        else
							_pageService.ChangePage(new AdminPanel());
					});
				}
				else
					ErrorMessageButton = "Неверный логин или пароль";
			});
		}, bool () =>
		{
			if (string.IsNullOrWhiteSpace(Username)
				|| string.IsNullOrWhiteSpace(Password))
			{
				ErrorMessage = "Пустые поля";
				ErrorMessageButton = ErrorMessageButton != string.Empty ? string.Empty : ErrorMessageButton;
			}
			else
				ErrorMessage = string.Empty;

			return ErrorMessage == string.Empty;
		});
		public DelegateCommand CancelCommand => new(() => _pageService.ChangePage(new Authorization()));



	}
}
