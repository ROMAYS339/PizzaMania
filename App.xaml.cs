using System.Windows;
using PizzaMania.Data;
using PizzaMania.Views;

namespace PizzaMania
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var context = new PizzaDbContext())
            {
                context.Database.EnsureCreated();
                context.EnsurePopulated();
            }

            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}