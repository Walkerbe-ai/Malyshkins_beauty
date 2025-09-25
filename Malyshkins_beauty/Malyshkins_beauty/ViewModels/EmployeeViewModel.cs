using Malyshkins_beauty.Services;
using System.Windows.Controls;

namespace Malyshkins_beauty.ViewModels
{
    public class EmployeeViewModel : BindableBase
    {
        private readonly PageService _pageService;
        private readonly UserService _userService;
        
        public bool IsEnabledProfile { get; set; } = false;
        public string FullName { get; set; } = UserSetting.Default.Name == string.Empty ? "Гость" : $"{UserSetting.Default.Surname} {UserSetting.Default.Name}";

        public List<UserModels> Employee { get; set; } = new List<UserModels>();
		public EmployeeViewModel(PageService pageService, UserService userService)
        {
            _pageService = pageService;
            _userService = userService;
            var kl = _userService.GetEmployee();
            Employee = kl;
            if (FullName != "Гость")
                IsEnabledProfile = true;

        }

		public DelegateCommand SelectCommand => new(() =>
        {
            if (Global.Employees.Count != 0)
				_pageService.ChangePage(new CalendarPage());
            
        });
        public DelegateCommand CancelCommand => new(() =>
        {
			//Global.Employees.Clear();
			//Global.CurrentCart.Clear();
		
			_pageService.ChangePage(new CatalogServices()); 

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
            _pageService.ChangePage(new Login());
        });
		public DelegateCommand ProfileCommand => new(() => _pageService.ChangePage(new Profile()));



	}
}
