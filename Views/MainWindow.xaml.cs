using System;
using System.Windows;
using System.Windows.Media.Animation;
using PizzaMania.Helpers;
using PizzaMania.Views;

namespace PizzaMania.Views
{
    public partial class MainWindow : Window
    {
        private bool menuIsOpen = false;

        public MainWindow()
        {
            InitializeComponent();
            UpdateUI();
            MainContent.Content = new MenuView();
        }

        private void ToggleMenu_Click(object sender, RoutedEventArgs e)
        {
            DoubleAnimation animation = new DoubleAnimation();
            animation.Duration = TimeSpan.FromSeconds(0.2);
            animation.To = menuIsOpen ? 50 : 200;
            menuIsOpen = !menuIsOpen;
            SidebarMenu.BeginAnimation(FrameworkElement.WidthProperty, animation);
        }

        private void LoginLogout_Click(object sender, RoutedEventArgs e)
        {
            if (Session.IsAuthenticated)
            {
                Session.CurrentUser = null;
                UpdateUI();
                MainContent.Content = new MenuView();
            }
            else
            {
                LoginWindow login = new LoginWindow();
                login.Show();
                Close();
            }
        }

        private void UpdateUI()
        {
            AdminPanelBtn.Visibility = Session.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            LoginLogout.Content = Session.IsAuthenticated ? "Выйти" : "Войти";
        }

        private void ShowMenu_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new MenuView();
        }

        private void ShowConstructor_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ConstructorView();
        }

        private void ShowCart_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new CartView();
        }

        private void ShowAdmin_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                MessageBox.Show("Доступ запрещён", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            MainContent.Content = new AdminView();
        }
    }
}