using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using PizzaMania.Data;
using PizzaMania.Models;
using PizzaMania.Helpers;

namespace PizzaMania.Views
{
    public partial class MenuView : UserControl
    {
        private readonly PizzaDbContext _context;
        private List<Pizza> _pizzas = new List<Pizza>();
        private List<Extra> _extras = new List<Extra>();

        public MenuView()
        {
            InitializeComponent();
            _context = new PizzaDbContext();
            LoadData();
        }

       
        private void LoadData()
        {
            _pizzas = _context.Pizzas
                .Include(p => p.PizzaIngredients)
                .ThenInclude(pi => pi.Ingredient)
                .ToList();

            foreach (var pizza in _pizzas)
            {
                if (pizza.PizzaIngredients != null && pizza.PizzaIngredients.Any())
                {
                    var ingredients = pizza.PizzaIngredients
                        .Where(pi => pi.Ingredient != null)
                        .Select(pi => pi.Ingredient.Name)
                        .Take(4)
                        .ToList();

                    pizza.Description = string.Join(", ", ingredients);

                    if (pizza.PizzaIngredients.Count > 4)
                    {
                        pizza.Description += "...";
                    }
                }
                else
                {
                    pizza.Description = "Классическая пицца";
                }

                pizza.ImagePath = ImageHelper.GetPizzaImagePath(pizza.Name);
            }

            _extras = _context.Extras.ToList();
            foreach (var extra in _extras)
            {
                extra.ImagePath = ImageHelper.GetPizzaImagePath(extra.Name);
            }

            var pizzasList = this.FindName("PizzasList") as ItemsControl;
            var extrasList = this.FindName("ExtrasList") as ItemsControl;

            if (pizzasList != null) pizzasList.ItemsSource = _pizzas;
            if (extrasList != null) extrasList.ItemsSource = _extras;
        }

        // Просмотр картинки пиццы
        private void ViewImage_Click(object sender, RoutedEventArgs e)
        {
            var pizza = (sender as Button)?.Tag as Pizza;
            if (pizza != null && !string.IsNullOrEmpty(pizza.ImagePath))
            {
                var viewer = new ImageViewer();
                viewer.Owner = Window.GetWindow(this);
                viewer.SetImage(pizza.ImagePath, pizza.Name ?? "Пицца");
                viewer.ShowDialog();
            }
            else
            {
                MessageBox.Show("Изображение не найдено", AppConstants.AppName,
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Просмотр картинки экстра
        private void ViewExtraImage_Click(object sender, RoutedEventArgs e)
        {
            var extra = (sender as Button)?.Tag as Extra;
            if (extra != null && !string.IsNullOrEmpty(extra.ImagePath))
            {
                var viewer = new ImageViewer();
                viewer.Owner = Window.GetWindow(this);
                viewer.SetImage(extra.ImagePath, extra.Name ?? "Товар");
                viewer.ShowDialog();
            }
            else
            {
                MessageBox.Show("Изображение не найдено", AppConstants.AppName,
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void AddPizzaToCart_Click(object sender, RoutedEventArgs e)
        {
            var pizza = (sender as Button)?.Tag as Pizza;
            if (pizza != null && pizza.Id != null)
            {
                CartView.AddItem(pizza.Id, null, null, pizza.Price, 1, pizza.Name ?? "Пицца");
                MessageBox.Show($"Пицца \"{pizza.Name}\" добавлена в корзину",
                    AppConstants.AppName, MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AddExtraToCart_Click(object sender, RoutedEventArgs e)
        {
            var extra = (sender as Button)?.Tag as Extra;
            if (extra != null && extra.Id != null)
            {
                CartView.AddItem(null, null, extra.Id, extra.Price, 1, extra.Name ?? "Доп. товар");
                MessageBox.Show($"\"{extra.Name}\" добавлен в корзину",
                    AppConstants.AppName, MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}