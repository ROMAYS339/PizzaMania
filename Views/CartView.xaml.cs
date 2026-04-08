using PizzaMania.Helpers;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PizzaMania.Views
{
    public partial class CartView : UserControl
    {
        public static ObservableCollection<CartItem> Items { get; set; } = new ObservableCollection<CartItem>();

        public CartView()
        {
            InitializeComponent();
            CartItemsList.ItemsSource = Items;
            UpdateTotal();
            Items.CollectionChanged += (s, e) => UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = Items.Sum(i => i.Price * i.Quantity);
            TotalText.Text = $"{total} ₽";
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as CartItem;
            if (item != null)
            {
                Items.Remove(item);
            }
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as CartItem;
            if (item != null)
            {
                item.Quantity++;
                UpdateTotal();
            }
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as CartItem;
            if (item != null && item.Quantity > 1)
            {
                item.Quantity--;
                UpdateTotal();
            }
            else if (item != null && item.Quantity == 1)
            {
                Items.Remove(item);
            }
        }

        private void CheckoutBtn_Click(object sender, RoutedEventArgs e)
        {
            if (Items.Count == 0)
            {
                ShowError(AppConstants.ErrorCartEmpty);
                return;
            }

            var orderWindow = new OrderWindow();
            orderWindow.Owner = Window.GetWindow(this);

            if (orderWindow.ShowDialog() == true)
            {
                Items.Clear();
                UpdateTotal();
                // MessageBox УДАЛЕН отсюда - теперь сообщение показывается только в OrderWindow
            }
        }

        private void ShowError(string msg)
        {
            ErrorText.Text = msg;
            ErrorText.Visibility = Visibility.Visible;
        }

        public static void AddItem(int? pizzaId, int? customPizzaId, int? extraId, decimal price, int quantity, string name = "Позиция")
        {
            // name теперь имеет значение по умолчанию, а не null
            string displayName = name;

            if (string.IsNullOrEmpty(displayName))
            {
                if (pizzaId.HasValue) displayName = "Пицца";
                else if (customPizzaId.HasValue) displayName = "Моя пицца";
                else if (extraId.HasValue) displayName = "Доп. товар";
                else displayName = "Позиция";
            }

            var existing = Items.FirstOrDefault(i => i.PizzaId == pizzaId && i.CustomPizzaId == customPizzaId && i.ExtraId == extraId);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                Items.Add(new CartItem
                {
                    PizzaId = pizzaId,
                    CustomPizzaId = customPizzaId,
                    ExtraId = extraId,
                    Price = price,
                    Quantity = quantity,
                    Name = displayName
                });
            }
        }
    }

    public class CartItem : INotifyPropertyChanged
    {
        public int? PizzaId { get; set; }
        public int? CustomPizzaId { get; set; }
        public int? ExtraId { get; set; }
        public decimal Price { get; set; }

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Quantity)));
            }
        }

        public string Name { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}