using Org.BouncyCastle.Asn1.X500;
using System.Net.Mail;

namespace Malyshkins_beauty.ViewModels
{
    public class CompleteRecordViewModel : BindableBase
    {
        public string Code { get; set; }
        public int number { get; set; }
        private readonly PageService _pageService;
        private readonly ProductService _productService;
        private readonly DocumentService _documentService;
		private static readonly Random rnd = new();

        public List<Order> Orders { get; set; }
        public CompleteRecordViewModel(PageService pageService, ProductService productService, DocumentService documentService)
        {
            _pageService = pageService;
            _productService = productService;
            _documentService = documentService;
            Orders = _productService.GetOrders();
            Random rand = new Random();
            number = rand.Next(1000, 10000);
            string smtpAddress = "smtp.mail.ru";
            int portNumber = 25;

            string fromAddress = "akim.mustafaev.2016@mail.ru";
            string toAddress = Orders[Orders.Count-1].Email;
            string subject = "Malyshkin's beauty";
            string body = $"Код подтверждения записи: {number}";

			using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(fromAddress);
                mail.To.Add(toAddress);
                mail.Subject = subject;
                mail.Body = body;

				using (SmtpClient smtp = new SmtpClient(smtpAddress, portNumber))
                {
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new System.Net.NetworkCredential("akim.mustafaev.2016@mail.ru", "ihrHeRcuREi7PF4ZJeLG");
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
        }
        public DelegateCommand LoginCommand => new(async () =>
        {
            if (Int32.Parse(Code)== number)
            {
                Orders[Orders.Count-1].IdStatus = 2;
                await _productService.SaveChangesAsync();
				int code = rnd.Next(100, 999);
                await _documentService.GetCheck(code);
				string projectPath = AppDomain.CurrentDomain.BaseDirectory;
				DateTime currentDate = DateTime.Now;
				string fileName = $"Ваша запись подтверждена.pdf";
				string filePath = Path.Combine(projectPath, fileName);
				Attachment attachment = new Attachment(filePath);
				string smtpAddress = "smtp.mail.ru";
				int portNumber = 25;

				string fromAddress = "akim.mustafaev.2016@mail.ru";
				string toAddress = Orders[Orders.Count - 1].Email;
				string subject = "Malyshkin's beauty";

				using (MailMessage mail = new MailMessage())
				{
					mail.From = new MailAddress(fromAddress);
					mail.To.Add(toAddress);
					mail.Subject = subject;
					mail.Attachments.Add(attachment);

					using (SmtpClient smtp = new SmtpClient(smtpAddress, portNumber))
					{
						smtp.UseDefaultCredentials = false;
						smtp.Credentials = new System.Net.NetworkCredential("akim.mustafaev.2016@mail.ru", "ihrHeRcuREi7PF4ZJeLG");
						smtp.EnableSsl = true;
						smtp.Send(mail);
					}
				}
                Global.CurrentCart.Clear();
                Global.Employees.Clear();
                Global.Dates.Clear();
                Global.Times.Clear();
				_pageService.ChangePage(new Login());
            }
        });
        


    }
}
