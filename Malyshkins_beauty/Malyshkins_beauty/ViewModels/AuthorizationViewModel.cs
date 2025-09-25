using System;
using System.Web;
using System.Net;
using System.IO;
using System.Net.Mail;
using System.Text;
using System.Windows.Controls;
using Org.BouncyCastle.Utilities.Net;

namespace Malyshkins_beauty.ViewModels
{
    public class AuthorizationViewModel : BindableBase
    {
        private readonly PageService _pageService;
        public AuthorizationViewModel(PageService pageService)
        {
            _pageService = pageService;

            
        }
        public DelegateCommand LoginCommand => new(() =>
        {
            _pageService.ChangePage(new Login());

        });
        public DelegateCommand CatalogCommand => new(() => _pageService.ChangePage(new CatalogServices()));
		public DelegateCommand RegistrCommand => new(() => _pageService.ChangePage(new Registration()));

		
	}
}
