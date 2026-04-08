using System;
using System.Linq;
using System.Windows;
using PizzaMania.Data;
using PizzaMania.Helpers;
using PizzaMania.Models;

namespace PizzaMania.Views
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string name = Name.Text.Trim();
            string phone = Phone.Text.Trim();
            string password = Password.Password;
            string confirm = ConfirmPassword.Password;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Заполните все поля");
                return;
            }

            if (password != confirm)
            {
                ShowError("Пароли не совпадают");
                return;
            }

            if (password.Length < 3)
            {
                ShowError("Пароль должен быть не менее 3 символов");
                return;
            }

            using (var context = new PizzaDbContext())
            {
                if (context.Users.Any(u => u.Name == name))
                {
                    ShowError("Пользователь с таким именем уже существует");
                    return;
                }

                if (context.Users.Any(u => u.Phone == phone))
                {
                    ShowError("Пользователь с таким телефоном уже существует");
                    return;
                }

                var user = new User
                {
                    Name = name,
                    Phone = phone,
                    PasswordHash = password,  // ВРЕМЕННО: храним открытый пароль!
                    Role = "Client",
                    RegistrationDate = DateTime.Now
                };

                context.Users.Add(user);
                context.SaveChanges();

                Session.CurrentUser = user;
                var mainWindow = new MainWindow();
                mainWindow.Show();
                Close();
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}