using Malyshkins_beauty.Data;

namespace Malyshkins_beauty
{
    internal class ViewModelLocator
    {
        private static ServiceProvider? _provider;
        private static IConfiguration? _configuration;
        public static void Init()
        {
            _configuration = new ConfigurationBuilder()
           .SetBasePath(Directory.GetCurrentDirectory())
           .AddJsonFile("appsettings.json")
           .Build();

            var services = new ServiceCollection();

            #region ViewModel

            services.AddTransient<MainWindowViewModel>();
            services.AddTransient<AdminPanelViewModel>();
            services.AddTransient<CalendarViewModel>();
            services.AddTransient<EmployeeProfileViewModel>();
            services.AddTransient<CompleteRecordViewModel>();
            services.AddTransient<EmployeeViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<ServicesViewModel>();
            services.AddTransient<OrderViewModel>();
            services.AddTransient<AuthorizationViewModel>();
            services.AddTransient<HistoryViewModel>();
			services.AddTransient<RegistrationViewModel>();
			services.AddTransient<AuthorizationViewModel>();
			services.AddTransient<ProfileViewModel>();

			#endregion

			#region Connection

			services.AddDbContext<ManikContext>(options =>
            {
                var conn = _configuration.GetConnectionString("LocalConnection");
                options.UseMySql(conn, ServerVersion.AutoDetect(conn));

            }, ServiceLifetime.Singleton);

            #endregion

            #region Services

            services.AddSingleton<PageService>();
			services.AddSingleton<UserService>();
			services.AddSingleton<ProductService>();
			services.AddSingleton<DocumentService>();



			#endregion

			_provider = services.BuildServiceProvider();
            
        }
        public MainWindowViewModel? MainWindowViewModel => _provider?.GetRequiredService<MainWindowViewModel>();
        public AdminPanelViewModel? AdminPanelViewModel => _provider?.GetRequiredService<AdminPanelViewModel>();
        public CalendarViewModel? CalendarViewModel => _provider?.GetRequiredService<CalendarViewModel>();
        public EmployeeProfileViewModel? EmployeeProfileViewModel => _provider?.GetRequiredService<EmployeeProfileViewModel>();
        public CompleteRecordViewModel? CompleteRecordViewModel => _provider?.GetRequiredService<CompleteRecordViewModel>();
        public EmployeeViewModel? EmployeeViewModel => _provider?.GetRequiredService<EmployeeViewModel>();
        public LoginViewModel? LoginViewModel => _provider?.GetRequiredService<LoginViewModel>();
        public ServicesViewModel? ServicesViewModel => _provider?.GetRequiredService<ServicesViewModel>();
        public OrderViewModel? OrderViewModel => _provider?.GetRequiredService<OrderViewModel>();
        public AuthorizationViewModel? AuthorizationViewModel => _provider?.GetRequiredService<AuthorizationViewModel>();
        public HistoryViewModel? HistoryViewModel => _provider?.GetRequiredService<HistoryViewModel>();
		public RegistrationViewModel? RegistrationViewModel => _provider?.GetRequiredService<RegistrationViewModel>();
		public ProfileViewModel? ProfileViewModel => _provider?.GetRequiredService<ProfileViewModel>();


	}
}
