using Malyshkins_beauty.Services;

namespace Malyshkins_beauty.ViewModels
{
    public class EmployeeProfileViewModel : BindableBase
    {
        private readonly PageService _pageService;
        private readonly ProductService _productService;
        private readonly DocumentService _documentService;
        public List<Order> Orders { get; set; }
        public List<CatalogService> catalog { get; set; }


        public EmployeeProfileViewModel(PageService pageService,ProductService productService, DocumentService documentService)
        {
            _pageService = pageService;
            _productService = productService;
            _documentService = documentService;
            var orders = _productService.GetOrders().Where(i => i.IdEmployee == UserSetting.Default.IdUser).ToList();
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
