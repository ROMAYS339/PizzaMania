using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using PizzaMania.Data;
using PizzaMania.Helpers;
using PizzaMania.Models;

namespace PizzaMania.Views
{
    public partial class ConstructorView : UserControl
    {
        private readonly PizzaDbContext _context;
        private List<IngredientItem> _selectedIngredients = new List<IngredientItem>();
        private decimal _currentPrice = 0;
        private Random _random = new Random();

        private class IngredientItem
        {
            public string Name { get; set; }
            public decimal Price { get; set; }
        }

        public ConstructorView()
        {
            InitializeComponent();
            _context = new PizzaDbContext();
            DrawBaseDough();
        }

        private void DrawBaseDough()
        {
            var dough = new Ellipse
            {
                Width = 380,
                Height = 380,
                Fill = Brushes.SandyBrown,
                Stroke = Brushes.SaddleBrown,
                StrokeThickness = 5
            };
            Canvas.SetLeft(dough, 10);
            Canvas.SetTop(dough, 10);
            PizzaCanvas.Children.Add(dough);
        }

        private void SauceBtn_Click(object sender, RoutedEventArgs e)
        {
            var sauce = new Ellipse
            {
                Width = 360,
                Height = 360,
                Fill = new SolidColorBrush(Color.FromArgb(180, 255, 99, 71)),
                Opacity = 0.7
            };
            Canvas.SetLeft(sauce, 20);
            Canvas.SetTop(sauce, 20);
            PizzaCanvas.Children.Add(sauce);
            AddIngredient("Томатный соус", 30);
        }

        private void CheeseBtn_Click(object sender, RoutedEventArgs e)
        {
            int centerX = 200;
            int centerY = 200;
            int radius = 170;

            for (int i = 0; i < 25; i++)
            {
                double angle = _random.NextDouble() * Math.PI * 2;
                double r = Math.Sqrt(_random.NextDouble()) * radius;
                double x = centerX + r * Math.Cos(angle) - 4;
                double y = centerY + r * Math.Sin(angle) - 4;

                var cheese = new Ellipse
                {
                    Width = 8,
                    Height = 8,
                    Fill = Brushes.Gold
                };
                Canvas.SetLeft(cheese, x);
                Canvas.SetTop(cheese, y);
                PizzaCanvas.Children.Add(cheese);
            }
            AddIngredient("Сыр", AppConstants.CheesePrice);
        }

        private void PepperoniBtn_Click(object sender, RoutedEventArgs e)
        {
            int centerX = 200;
            int centerY = 200;
            int radius = 160;

            for (int i = 0; i < 12; i++)
            {
                double angle = _random.NextDouble() * Math.PI * 2;
                double r = Math.Sqrt(_random.NextDouble()) * radius;
                double x = centerX + r * Math.Cos(angle) - 9;
                double y = centerY + r * Math.Sin(angle) - 9;

                var pepper = new Ellipse
                {
                    Width = 18,
                    Height = 18,
                    Fill = Brushes.DarkRed,
                    Stroke = Brushes.Brown,
                    StrokeThickness = 1
                };
                Canvas.SetLeft(pepper, x);
                Canvas.SetTop(pepper, y);
                PizzaCanvas.Children.Add(pepper);
            }
            AddIngredient("Пепперони", AppConstants.PepperoniPrice);
        }

        private void MushroomsBtn_Click(object sender, RoutedEventArgs e)
        {
            int centerX = 200;
            int centerY = 200;
            int radius = 165;

            for (int i = 0; i < 10; i++)
            {
                double angle = _random.NextDouble() * Math.PI * 2;
                double r = Math.Sqrt(_random.NextDouble()) * radius;
                double x = centerX + r * Math.Cos(angle) - 7;
                double y = centerY + r * Math.Sin(angle) - 7;

                var mushroom = new Ellipse
                {
                    Width = 14,
                    Height = 14,
                    Fill = Brushes.LightGray,
                    Stroke = Brushes.Gray,
                    StrokeThickness = 1
                };
                Canvas.SetLeft(mushroom, x);
                Canvas.SetTop(mushroom, y);
                PizzaCanvas.Children.Add(mushroom);
            }
            AddIngredient("Грибы", AppConstants.MushroomsPrice);
        }

        private void DoughBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!_selectedIngredients.Any(i => i.Name == "Тесто"))
                AddIngredient("Тесто", 100);
            else
                MessageBox.Show("Тесто уже добавлено", AppConstants.AppName, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AddIngredient(string name, decimal price)
        {
            if (_selectedIngredients.Any(i => i.Name == name))
            {
                MessageBox.Show($"Ингредиент '{name}' уже добавлен", AppConstants.AppName, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _selectedIngredients.Add(new IngredientItem { Name = name, Price = price });
            _currentPrice += price;
            PriceText.Text = $"{_currentPrice} ₽";
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsAuthenticated)
            {
                MessageBox.Show("Необходимо войти в аккаунт, чтобы сохранить конструкцию.", AppConstants.AppName, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedIngredients.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один ингредиент", AppConstants.AppName, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show(AppConstants.SuccessPizzaSaved, AppConstants.AppName, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AddToCartBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedIngredients.Count == 0)
            {
                MessageBox.Show("Добавьте ингредиенты в пиццу", AppConstants.AppName, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newCustom = new CustomPizza
            {
                UserId = Session.CurrentUser?.Id,
                Name = $"Конструкция {DateTime.Now:HH:mm}",
                TotalPrice = _currentPrice,
                CreatedAt = DateTime.Now
            };
            _context.CustomPizzas.Add(newCustom);
            _context.SaveChanges();

            CartView.AddItem(null, newCustom.Id, null, _currentPrice, 1);
            MessageBox.Show(AppConstants.SuccessAddedToCart, AppConstants.AppName, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            PizzaCanvas.Children.Clear();
            _selectedIngredients.Clear();
            _currentPrice = 0;
            PriceText.Text = "0 ₽";
            DrawBaseDough();
        }
    }
}