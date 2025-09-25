using iText.IO.Font;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Properties;
using Malyshkins_beauty.Data.Models;
using Paragraph = iText.Layout.Element.Paragraph;
using Table = iText.Layout.Element.Table;

namespace Malyshkins_beauty.Services
{
    public class DocumentService
    {
        public async Task GetCheck(int OrderNumber)
        {
            Func<int> GetFullPrice = () =>
            {
                int ammount = 0;
                foreach (var item in Global.CurrentCart)
                {
                    ammount += (int)item.CostService;
                }
                return ammount;
            };

            PdfWriter writer = new($"Ваша запись подтверждена..pdf");
            PdfDocument pdf = new(writer);
            Document document = new(pdf);

            PdfFont comic = PdfFontFactory.CreateFont(@"C:\Windows\Fonts\TIMES.ttf", PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_NOT_EMBEDDED);

            var content = new Paragraph($"ИП «Malyshkin's beauty»")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.LEFT)
                .SetFont(comic)
                .SetFontSize(12);

            document.Add(content);

            content = new Paragraph($"Запись № {string.Format("{0}", OrderNumber)} от {DateOnly.FromDateTime(DateTime.Now).ToString("D")}")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(16);

            document.Add(content);

            var table = new Table(3)
                .SetWidth(UnitValue.CreatePercentValue(100))
                .SetHeight(UnitValue.CreatePercentValue(100))
                .SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.CENTER);

            table.AddCell(new Paragraph("№ п/п")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            table.AddCell(new Paragraph("Наименование услуги")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            table.AddCell(new Paragraph("Цена ")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            for (int i = 0; i < Global.CurrentCart.Count; i++)
            {
                table.AddCell(new Paragraph((i+1).ToString())
                   .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                   .SetFont(comic)
                   .SetFontSize(14));

                table.AddCell(new Paragraph(Global.CurrentCart[i].NameService)
                   .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                   .SetFont(comic)
                   .SetFontSize(14));

                table.AddCell(new Paragraph(string.Format("{0:C0}", Global.CurrentCart[i].CostService))
					.SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
					.SetFont(comic)
					.SetFontSize(14));


			}

            table.AddCell(new Paragraph("Итого")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            table.AddCell(new Paragraph(" ")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));
            table.AddCell(new Paragraph(string.Format("{0:C0}", GetFullPrice()))
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            document.Add(table);

			content = new Paragraph($"Сотрудник: {Global.Employees[0].Surname} {Global.Employees[0].Name}")
				.SetTextAlignment(iText.Layout.Properties.TextAlignment.LEFT)
				.SetFont(comic)
				.SetFontSize(16);

			document.Add(content);

			content = new Paragraph($"Дата записи: {Global.Dates[0].Date.ToString("D")} в {Global.Times[0].TimeStart}")
				.SetTextAlignment(iText.Layout.Properties.TextAlignment.LEFT)
				.SetFont(comic)
				.SetFontSize(16);

			document.Add(content);

			document.Close();

            await Task.CompletedTask;
        }

        public async Task GetRevenue(List<CatalogService> orders, string SelectPeriod)
        {
            
            DateTime now = DateTime.Now.Date;
            DateTime oneWeekAgo = now.AddDays(-7);
            DateTime oneMonthAgo = now.AddMonths(-1);
            DateTime oneYearsAgo = now.AddYears(-1);
            //List<CatalogService> orders1 = new List<CatalogService>();
            Func<int> GetFullPrice = () =>
            {
                int ammount = 0;
                foreach (var item in orders)
                {
                    switch (SelectPeriod)
                    {
                        case "За текущий день":
                            if (item.IdOrderNavigation.DataOrder == now)
                                ammount += (int)item.CostServices;
                            break;
                        case "За неделю":
                            if (item.IdOrderNavigation.DataOrder >= oneWeekAgo)
                                ammount += (int)item.CostServices; 
                            break;
                        case "За месяц":
                            if (item.IdOrderNavigation.DataOrder >= oneMonthAgo)
                                ammount += (int)item.CostServices; 
                            break;
                        case "За год":
                            if (item.IdOrderNavigation.DataOrder >= oneYearsAgo)
                                ammount += (int)item.CostServices;
                            break;

                    }
                }
                return ammount;
            };

            PdfWriter writer = new($"Отчет по выручке {SelectPeriod}.pdf");
            PdfDocument pdf = new(writer);
            Document document = new(pdf);

            PdfFont comic = PdfFontFactory.CreateFont(@"C:\Windows\Fonts\TIMES.ttf", PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_NOT_EMBEDDED);

            var content = new Paragraph($"ИП «Malyshkin's beauty»")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.LEFT)
                .SetFont(comic)
                .SetFontSize(12);

            document.Add(content);

            content = new Paragraph($"Отчет по выручке от {DateOnly.FromDateTime(DateTime.Now).ToString("D")} {SelectPeriod} ")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(16);

            document.Add(content);

            var table = new Table(4)
                .SetWidth(UnitValue.CreatePercentValue(90))
                .SetHeight(UnitValue.CreatePercentValue(90))
                .SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.CENTER);

            table.AddCell(new Paragraph("№ п/п")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            table.AddCell(new Paragraph("Цена услуги")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            table.AddCell(new Paragraph("Название услуги")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            table.AddCell(new Paragraph("Сотрудник")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));
            int p = 0;
            foreach (var item in orders)
            {
                switch (SelectPeriod)
                {
                    case "За текущий день":
                        if (item.IdOrderNavigation.DataOrder == now)
                        {
                            table.AddCell(new Paragraph((p+1).ToString())
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetFont(comic)
                                .SetFontSize(14));

                            table.AddCell(new Paragraph(string.Format("{0:C0}",item.CostServices))
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));

                            table.AddCell(new Paragraph(item.IdServiceNavigation.NameService)
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetFont(comic)
                                .SetFontSize(14));

                            table.AddCell(new Paragraph($"{item.IdOrderNavigation.IdEmployeeNavigation.Surname} {item.IdOrderNavigation.IdEmployeeNavigation.Name}")
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));
                            p++;
                        }
                        break;
                    case "За неделю":
                        if (item.IdOrderNavigation.DataOrder >= oneWeekAgo)
                        {
                            table.AddCell(new Paragraph((p + 1).ToString())
                                                           .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                                           .SetFont(comic)
                                                           .SetFontSize(14));

                            table.AddCell(new Paragraph(string.Format("{0:C0}", item.CostServices))
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));

                            table.AddCell(new Paragraph(item.IdServiceNavigation.NameService)
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetFont(comic)
                                .SetFontSize(14));

                            table.AddCell(new Paragraph($"{item.IdOrderNavigation.IdEmployeeNavigation.Surname} {item.IdOrderNavigation.IdEmployeeNavigation.Name}")
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));
                            p++;
                        }
                        break;
                    case "За месяц":
                        if (item.IdOrderNavigation.DataOrder >= oneMonthAgo)
                        {

                            table.AddCell(new Paragraph((p + 1).ToString())
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));

                            table.AddCell(new Paragraph(string.Format("{0:C0}", item.CostServices))
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));

                            table.AddCell(new Paragraph(item.IdServiceNavigation.NameService)
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetFont(comic)
                                .SetFontSize(14));

                            table.AddCell(new Paragraph($"{item.IdOrderNavigation.IdEmployeeNavigation.Surname} {item.IdOrderNavigation.IdEmployeeNavigation.Name}")
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));
                            p++;
                        }
                        break;
                    case "За год":
                        if (item.IdOrderNavigation.DataOrder >= oneYearsAgo)
                        {
                            table.AddCell(new Paragraph((p + 1).ToString())
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));

                            table.AddCell(new Paragraph(string.Format("{0:C0}", item.CostServices))
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));

                            table.AddCell(new Paragraph(item.IdServiceNavigation.NameService)
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetFont(comic)
                                .SetFontSize(14));

                            table.AddCell(new Paragraph($"{item.IdOrderNavigation.IdEmployeeNavigation.Surname} {item.IdOrderNavigation.IdEmployeeNavigation.Name}")
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));
                            p++;

                        }
                        break;
                }
            }
            

            table.AddCell(new Paragraph("Итого")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            table.AddCell(new Paragraph(" ")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));
            table.AddCell(new Paragraph(" ")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));
            table.AddCell(new Paragraph(string.Format("{0:C0}", GetFullPrice()))
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            document.Add(table);

            document.Close();

            await Task.CompletedTask;
        }
        public async Task GetRevenue1(List<CatalogService> orders, string SelectPeriod, User SelectedEmployee)
        {

            DateTime now = DateTime.Now.Date;
            DateTime oneWeekAgo = now.AddDays(-7);
            DateTime oneMonthAgo = now.AddMonths(-1);
            DateTime oneYearsAgo = now.AddYears(-1);
            //List<CatalogService> orders1 = new List<CatalogService>();
            Func<int> GetFullPrice = () =>
            {
                int ammount = 0;
                foreach (var item in orders)
                {
                    switch (SelectPeriod)
                    {
                        case "За текущий день":
                            if (item.IdOrderNavigation.DataOrder == now && item.IdOrderNavigation.IdEmployeeNavigation == SelectedEmployee)
                                ammount += (int)item.CostServices;
                            break;
                        case "За неделю":
                            if (item.IdOrderNavigation.DataOrder >= oneWeekAgo && item.IdOrderNavigation.IdEmployeeNavigation == SelectedEmployee)
                                ammount += (int)item.CostServices;
                            break;
                        case "За месяц":
                            if (item.IdOrderNavigation.DataOrder >= oneMonthAgo && item.IdOrderNavigation.IdEmployeeNavigation == SelectedEmployee)
                                ammount += (int)item.CostServices;
                            break;
                        case "За год":
                            if (item.IdOrderNavigation.DataOrder >= oneYearsAgo && item.IdOrderNavigation.IdEmployeeNavigation == SelectedEmployee)
                                ammount += (int)item.CostServices;
                            break;

                    }
                }
                return ammount;
            };

            PdfWriter writer = new($"Отчет по выручке сотрудника {SelectedEmployee.Surname} {SelectedEmployee.Name} {SelectPeriod}.pdf");
            PdfDocument pdf = new(writer);
            Document document = new(pdf);

            PdfFont comic = PdfFontFactory.CreateFont(@"C:\Windows\Fonts\TIMES.ttf", PdfEncodings.IDENTITY_H, PdfFontFactory.EmbeddingStrategy.PREFER_NOT_EMBEDDED);

            var content = new Paragraph($"ИП «Malyshkin's beauty»")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.LEFT)
                .SetFont(comic)
                .SetFontSize(12);

            document.Add(content);

            content = new Paragraph($"Отчет по выручке от {DateOnly.FromDateTime(DateTime.Now).ToString("D")} {SelectedEmployee.Surname} {SelectedEmployee.Name} {SelectPeriod} ")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(16);

            document.Add(content);

            var table = new Table(3)
                .SetWidth(UnitValue.CreatePercentValue(100))
                .SetHeight(UnitValue.CreatePercentValue(100))
                .SetHorizontalAlignment(iText.Layout.Properties.HorizontalAlignment.CENTER);

            table.AddCell(new Paragraph("№ п/п")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            table.AddCell(new Paragraph("Цена услуги")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            table.AddCell(new Paragraph("Название услуги")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            int p = 0;
            foreach (var item in orders)
            {
                switch (SelectPeriod)
                {
                    case "За текущий день":
                        if (item.IdOrderNavigation.DataOrder == now && item.IdOrderNavigation.IdEmployeeNavigation == SelectedEmployee)
                        {
                            table.AddCell(new Paragraph((p + 1).ToString())
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetFont(comic)
                                .SetFontSize(14));

                            table.AddCell(new Paragraph(string.Format("{0:C0}", item.CostServices))
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));

                            table.AddCell(new Paragraph(item.IdServiceNavigation.NameService)
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetFont(comic)
                                .SetFontSize(14));

                            p++;
                        }
                        break;
                    case "За неделю":
                        if (item.IdOrderNavigation.DataOrder >= oneWeekAgo && item.IdOrderNavigation.IdEmployeeNavigation == SelectedEmployee)
                        {
                            table.AddCell(new Paragraph((p + 1).ToString())
                                                           .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                                           .SetFont(comic)
                                                           .SetFontSize(14));

                            table.AddCell(new Paragraph(string.Format("{0:C0}", item.CostServices))
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));

                            table.AddCell(new Paragraph(item.IdServiceNavigation.NameService)
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetFont(comic)
                                .SetFontSize(14));

                           
                            p++;
                        }
                        break;
                    case "За месяц":
                        if (item.IdOrderNavigation.DataOrder >= oneMonthAgo && item.IdOrderNavigation.IdEmployeeNavigation == SelectedEmployee)
                        {

                            table.AddCell(new Paragraph((p + 1).ToString())
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));

                            table.AddCell(new Paragraph(string.Format("{0:C0}", item.CostServices))
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));

                            table.AddCell(new Paragraph(item.IdServiceNavigation.NameService)
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetFont(comic)
                                .SetFontSize(14));

                            
                            p++;
                        }
                        break;
                    case "За год":
                        if (item.IdOrderNavigation.DataOrder >= oneYearsAgo && item.IdOrderNavigation.IdEmployeeNavigation == SelectedEmployee)
                        {
                            table.AddCell(new Paragraph((p + 1).ToString())
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));

                            table.AddCell(new Paragraph(string.Format("{0:C0}", item.CostServices))
                               .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                               .SetFont(comic)
                               .SetFontSize(14));

                            table.AddCell(new Paragraph(item.IdServiceNavigation.NameService)
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                                .SetFont(comic)
                                .SetFontSize(14));

                          
                            p++;

                        }
                        break;
                }
            }


            table.AddCell(new Paragraph("Итого")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            table.AddCell(new Paragraph(" ")
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));
            
            table.AddCell(new Paragraph(string.Format("{0:C0}", GetFullPrice()))
                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                .SetFont(comic)
                .SetFontSize(14));

            document.Add(table);

            document.Close();

            await Task.CompletedTask;
        }
       
    }
}
