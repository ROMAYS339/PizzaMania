using System;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using PizzaMania.Data;
using PizzaMania.Helpers;

namespace PizzaMania.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string identifier = Identifier.Text.Trim();
            string password = Password.Password;

            if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите имя/телефон и пароль");
                return;
            }

            using (var context = new PizzaDbContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Name == identifier || u.Phone == identifier);

                if (user == null)
                {
                    ShowError("Пользователь не найден");
                    return;
                }

                // ПРЯМОЕ СРАВНЕНИЕ (временно, для тестов)
                if (password != user.PasswordHash)
                {
                    ShowError("Неверный пароль");
                    return;
                }

                Session.CurrentUser = user;
                OpenMainWindow();
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Show();
            Close();
        }

        private void GuestLogin_Click(object sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;
            OpenMainWindow();
        }

        private void OpenMainWindow()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}