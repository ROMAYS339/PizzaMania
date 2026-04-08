using Microsoft.EntityFrameworkCore;
using PizzaMania.Data;
using PizzaMania.Helpers;
using PizzaMania.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PizzaMania.Views
{
    public partial class AdminView : UserControl
    {
        private readonly PizzaDbContext _context;
        private Pizza _selectedPizza;
        private Ingredient _selectedIngredient;
        private Extra _selectedExtra;

        public AdminView()
        {
            InitializeComponent();
            _context = new PizzaDbContext();
            LoadPizzas();
            LoadIngredients();
            LoadExtras();
            LoadOrders();
        }

        private void LoadPizzas()
        {
            PizzasList.ItemsSource = _context.Pizzas.ToList();
        }

        private void LoadIngredients()
        {
            IngredientsList.ItemsSource = _context.Ingredients.ToList();
        }

        private void LoadExtras()
        {
            ExtrasList.ItemsSource = _context.Extras.ToList();
        }

        private void LoadOrders()
        {
            var orders = _context.Orders
                .Include(o => o.User)
                .Select(o => new
                {
                    o.Id,
                    CustomerName = o.User != null ? o.User.Name : (o.GuestName ?? "Гость"),
                    o.Address,
                    o.TotalAmount,
                    o.Status
                }).ToList();
            OrdersGrid.ItemsSource = orders;
        }

        private void AddPizza_Click(object sender, RoutedEventArgs e)
        {
            string name = PizzaNameBox.Text.Trim();
            if (!decimal.TryParse(PizzaPriceBox.Text, out decimal price))
            {
                MessageBox.Show("Некорректная цена");
                return;
            }
            if (string.IsNullOrEmpty(name)) return;

            _context.Pizzas.Add(new Pizza { Name = name, Price = price });
            _context.SaveChanges();
            LoadPizzas();
            PizzaNameBox.Clear();
            PizzaPriceBox.Clear();
        }

        private void EditPizza_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPizza == null) return;
            if (!string.IsNullOrEmpty(PizzaNameBox.Text))
                _selectedPizza.Name = PizzaNameBox.Text;
            if (decimal.TryParse(PizzaPriceBox.Text, out decimal price))
                _selectedPizza.Price = price;
            _context.SaveChanges();
            LoadPizzas();
            PizzaNameBox.Clear();
            PizzaPriceBox.Clear();
        }

        private void DeletePizza_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPizza == null) return;
            _context.Pizzas.Remove(_selectedPizza);
            _context.SaveChanges();
            LoadPizzas();
            _selectedPizza = null;
        }

        private void PizzasList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedPizza = PizzasList.SelectedItem as Pizza;
            if (_selectedPizza != null)
            {
                PizzaNameBox.Text = _selectedPizza.Name;
                PizzaPriceBox.Text = _selectedPizza.Price.ToString();
            }
        }

        private void AddIngredient_Click(object sender, RoutedEventArgs e)
        {
            string name = IngredientNameBox.Text.Trim();
            if (!decimal.TryParse(IngredientStockBox.Text, out decimal stock))
                stock = 0;
            string unit = IngredientUnitBox.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;

            _context.Ingredients.Add(new Ingredient { Name = name, Stock = (int)stock, Unit = unit });
            _context.SaveChanges();
            LoadIngredients();
            IngredientNameBox.Clear();
            IngredientStockBox.Clear();
            IngredientUnitBox.Clear();
        }

        private void UpdateStock_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedIngredient == null) return;
            if (!decimal.TryParse(IngredientStockBox.Text, out decimal stock)) return;
            _selectedIngredient.Stock = (int)stock;
            _context.SaveChanges();
            LoadIngredients();
        }

        private void IngredientsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedIngredient = IngredientsList.SelectedItem as Ingredient;
            if (_selectedIngredient != null)
            {
                IngredientNameBox.Text = _selectedIngredient.Name;
                IngredientStockBox.Text = _selectedIngredient.Stock.ToString();
                IngredientUnitBox.Text = _selectedIngredient.Unit;
            }
        }

        private void AddExtra_Click(object sender, RoutedEventArgs e)
        {
            string name = ExtraNameBox.Text.Trim();
            if (!decimal.TryParse(ExtraPriceBox.Text, out decimal price)) return;
            if (string.IsNullOrEmpty(name)) return;

            _context.Extras.Add(new Extra { Name = name, Price = price });
            _context.SaveChanges();
            LoadExtras();
            ExtraNameBox.Clear();
            ExtraPriceBox.Clear();
        }

        private void DeleteExtra_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedExtra == null) return;
            _context.Extras.Remove(_selectedExtra);
            _context.SaveChanges();
            LoadExtras();
            _selectedExtra = null;
        }

        private void ExtrasList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedExtra = ExtrasList.SelectedItem as Extra;
            if (_selectedExtra != null)
            {
                ExtraNameBox.Text = _selectedExtra.Name;
                ExtraPriceBox.Text = _selectedExtra.Price.ToString();
            }
        }

        private void CompleteOrder_Click(object sender, RoutedEventArgs e)
        {
            dynamic order = (sender as Button)?.Tag;
            if (order == null) return;
            int id = order.Id;
            var dbOrder = _context.Orders.Find(id);
            if (dbOrder != null && dbOrder.Status == "New")
            {
                dbOrder.Status = "Completed";
                _context.SaveChanges();
                LoadOrders();
            }
        }

        private void CancelOrder_Click(object sender, RoutedEventArgs e)
        {
            dynamic order = (sender as Button)?.Tag;
            if (order == null) return;
            int id = order.Id;
            var dbOrder = _context.Orders.Find(id);
            if (dbOrder != null && dbOrder.Status == "New")
            {
                dbOrder.Status = "Cancelled";
                _context.SaveChanges();
                LoadOrders();
            }
        }

        private void PopularPizzas_Click(object sender, RoutedEventArgs e)
        {
            var popular = _context.OrderItems
                .Where(oi => oi.PizzaId != null)
                .GroupBy(oi => oi.PizzaId)
                .Select(g => new { PizzaId = g.Key, Count = g.Sum(oi => oi.Quantity) })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .Join(_context.Pizzas, x => x.PizzaId, p => p.Id, (x, p) => new { p.Name, x.Count })
                .ToList();
            ReportGrid.ItemsSource = popular;
        }

        private void Revenue_Click(object sender, RoutedEventArgs e)
        {
            var revenue = _context.Orders
                .Where(o => o.Status == "Completed")
                .Sum(o => o.TotalAmount);
            ReportGrid.ItemsSource = new[] { new { Выручка = $"{revenue} ₽" } };
        }

        private void StockReport_Click(object sender, RoutedEventArgs e)
        {
            var stock = _context.Ingredients
                .Select(i => new { i.Name, i.Stock, i.Unit })
                .ToList();
            ReportGrid.ItemsSource = stock;
        }
    }
}