using AutoMapper;
using Malyshkins_beauty.Data;
using System.Runtime.CompilerServices;

namespace Malyshkins_beauty.Services
{
    public class ProductService
    {
        private readonly IMapper _mapper;
        private readonly ManikContext _manikContext;
        public ProductService(ManikContext manikContext)
        {
			_manikContext = manikContext;
			
		}
        public List<Service> GetServices() => _manikContext.Services.ToList();
		public List<CategoryService> GetCategory() => _manikContext.CategoryServices.ToList();
        public List<Statusorder> GetStatusOrder() => _manikContext.Statusorders.ToList();
        public List<CatalogService> GetCatalogService() => _manikContext.CatalogServices.ToList();

        public async Task<List<string>> GetAllServiceName() => await _manikContext.Services.Select(u => u.NameService).AsNoTracking().ToListAsync();

		public List<Order> GetOrders() => _manikContext.Orders.ToList();
        public async Task SaveChangesAsync() => await _manikContext.SaveChangesAsync();
		public async Task<Service> RemoveServiceAsync(Service foo)
		{
			try
			{
				_manikContext.Services.Remove(foo);
				await _manikContext.SaveChangesAsync();

			}
			catch
			{
				MessageBox.Show("Невозможно удалить. Услуга уже используется в записи", "Ошибочка");
			}
			return foo;

		}
		public async Task AddNewOrder(string NameClient, string NumberPhone, int IdEmployee, DateTime DataOrder, TimeOnly StartTimeOrder, TimeOnly FinalTimeOrder, string Email)
		{
			await _manikContext.Orders.AddAsync(new Order
			{
				NameClient = NameClient,
				NumberPhone = NumberPhone,
				IdEmployee = IdEmployee,
				DataOrder = DataOrder,
				StartTimeOrder = StartTimeOrder,
				IdStatus = 1,
				FinalTimeOrder = FinalTimeOrder,
                Email = Email

            });
			await _manikContext.SaveChangesAsync();
		}
        public async Task AddNewOrderCatalog(int? CostServices, int? IdService, int IdOrder)
        {
            await _manikContext.CatalogServices.AddAsync(new CatalogService
            {
                CostServices = CostServices,
                IdService = IdService,
                IdOrder = IdOrder

            });
            await _manikContext.SaveChangesAsync();
        }
		public async Task AddNewService(string NameService, int CostService, int IdCategory, string DescService, TimeOnly TimeService)
		{
			await _manikContext.Services.AddAsync(new Service
			{
				NameService = NameService,
				CostService = CostService,
				IdCategory = IdCategory,
				DescriptionService = DescService,
				TimeService = TimeService
				
			});
			await _manikContext.SaveChangesAsync();
		}

	}
}
