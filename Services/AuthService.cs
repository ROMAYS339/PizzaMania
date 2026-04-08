using System.Linq;
using PizzaMania.Data;
using PizzaMania.Models;
using PizzaMania.Helpers;

namespace PizzaMania.Services
{
    public class AuthService
    {
        private readonly PizzaDbContext _context;

        public AuthService(PizzaDbContext context)
        {
            _context = context;
        }

        public User Register(string name, string phone, string password)
        {
            if (!ValidationHelper.IsValidUsername(name))
                return null;

            if (!ValidationHelper.IsValidPhone(phone))
                return null;

            // Временная проверка сложности пароля (без PasswordHelper)
            if (string.IsNullOrWhiteSpace(password) || password.Length < 3)
                return null;

            if (_context.Users.Any(u => u.Name == name || u.Phone == phone))
                return null;

            var user = new User
            {
                Name = name,
                Phone = ValidationHelper.FormatPhone(phone),
                PasswordHash = password, // ВРЕМЕННО: храним пароль в открытом виде
                Role = AppConstants.RoleClient,
                RegistrationDate = System.DateTime.Now
            };

            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        public User Login(string identifier, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Name == identifier || u.Phone == identifier);

            // Прямое сравнение паролей (без BCrypt)
            if (user == null || password != user.PasswordHash)
                return null;

            Session.CurrentUser = user;
            return user;
        }

        public void Logout()
        {
            Session.CurrentUser = null;
        }
    }
}