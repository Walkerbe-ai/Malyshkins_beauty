namespace Malyshkins_beauty.ViewModels
{
    public class HistoryViewModel : BindableBase
    {
        private readonly PageService _pageService;
        private readonly ProductService _productService;
        public List<Order> Orders { get; set; }

        public HistoryViewModel(PageService pageService, ProductService productService)
        {
            _pageService = pageService;
            _productService = productService;
            var orders = _productService.GetOrders().Where(i => i.NumberPhone == UserSetting.Default.NumberPhone).ToList(); 
            Orders = orders;
        }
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
