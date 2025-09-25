using AutoMapper;
using Malyshkins_beauty.Data;
using System.Collections.Generic;

namespace Malyshkins_beauty.Services
{
    public class UserService
    {
        private readonly ManikContext _manikContext;
        private readonly IMapper _mapper;
        public UserService(ManikContext manikContext)
        {
            _manikContext = manikContext;
            _mapper = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<User, UserModels>();
            }).CreateMapper();
        }
        public List<User> GetUsers() => _manikContext.Users.ToList();
        public List<User> GetEmpl() => _manikContext.Users.Where(u => u.Role == 2).ToList();
        public List<UserModels> GetEmployee()
        {
            List<UserModels> dbProduct = new();
            dbProduct = _mapper.Map<List<UserModels>>(_manikContext.Users.Where(u => u.Role == 2).ToList());
            return dbProduct;
        }
        public async Task SaveChangesAsync() => await _manikContext.SaveChangesAsync();

        public async Task<bool> AuthorizationAsync(string username, string password)
        {
            var user = await _manikContext.Users.SingleOrDefaultAsync(u => u.Login == username);
            if (user == null)
                return false;
            if (user.Password.Equals(password))
            {
                await _manikContext.Roles.ToListAsync();
                UserSetting.Default.Surname = user.Surname;
                UserSetting.Default.Name = user.Name;
                UserSetting.Default.NumberPhone = user.NumberPhone;
				UserSetting.Default.Email = user.Email;
				UserSetting.Default.Role = user.RoleNavigation.IdRole;
                UserSetting.Default.Login = user.Login;
                UserSetting.Default.Password = user.Password;
                UserSetting.Default.IdUser = user.IdUser;
                return true;
            }
            return false;
        }
        public async Task<List<string>> GetAllUserLogin() => await _manikContext.Users.Select(u => u.Login).AsNoTracking().ToListAsync();

        public async Task AddNewUser(string UserSurname, string UserName, string UserLogin, string UserPassword, string NumberPhone, string Email)
        {
            await _manikContext.Users.AddAsync(new User
            {
                Surname = UserSurname,
                Name = UserName,
                Login = UserLogin,
                Password = UserPassword,
                NumberPhone = NumberPhone,
                Email = Email,
                Role = 4
            });
            await _manikContext.SaveChangesAsync();
        }
        public async Task AddNewEmployee(string UserSurname, string UserName, string UserLogin, string UserPassword, string NumberPhone, string Email)
        {
            await _manikContext.Users.AddAsync(new User
            {
                Surname = UserSurname,
                Name = UserName,
                Login = UserLogin,
                Password = UserPassword,
                NumberPhone = NumberPhone,
                Email = Email,
                Role = 2
            });
            await _manikContext.SaveChangesAsync();
        }
    }
}
