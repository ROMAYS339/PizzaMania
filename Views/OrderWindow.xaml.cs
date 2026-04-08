using System;
using System.Linq;
using System.Windows;
using PizzaMania.Data;
using PizzaMania.Helpers;
using PizzaMania.Services;

namespace PizzaMania.Views
{
    public partial class OrderWindow : Window
    {
        private bool _isConfirmed = false;

        public OrderWindow()
        {
            InitializeComponent();
            DeliveryDate.SelectedDate = DateTime.Today;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            string address = AddressBox.Text.Trim();
            string phone = PhoneBox.Text.Trim();
            DateTime? date = DeliveryDate.SelectedDate;
            string timeStr = DeliveryTime.Text.Trim();

            if (string.IsNullOrWhiteSpace(address))
            {
                ShowError(AppConstants.ErrorInvalidAddress);
                return;
            }

            if (!ValidationHelper.IsValidPhone(phone))
            {
                ShowError(AppConstants.ErrorInvalidPhone);
                return;
            }

            if (!date.HasValue)
            {
                ShowError("Выберите дату доставки");
                return;
            }

            if (!TimeSpan.TryParse(timeStr, out var time))
            {
                ShowError("Введите время в формате ЧЧ:ММ");
                return;
            }

            DateTime deliveryDateTime = date.Value + time;

            if (!ValidationHelper.IsValidDeliveryTime(deliveryDateTime))
            {
                ShowError(AppConstants.ErrorInvalidTime);
                return;
            }

            var items = CartView.Items.Select(item => (
                pizzaId: item.PizzaId,
                customPizzaId: item.CustomPizzaId,
                extraId: item.ExtraId,
                quantity: item.Quantity,
                price: item.Price
            )).ToList();

            var orderService = new OrderService(new PizzaDbContext());
            bool success = orderService.CreateOrder(address, deliveryDateTime, phone, items);

            if (success)
            {
                _isConfirmed = true;
                DialogResult = true;
                Close();
            }
            else
            {
                ShowError(AppConstants.ErrorNoIngredients);
            }
        }

        private void ShowError(string msg)
        {
            ErrorText.Text = msg;
            ErrorText.Visibility = Visibility.Visible;
        }

        // Свойство, чтобы проверить, был ли заказ подтвержден
        public bool IsConfirmed => _isConfirmed;
    }
}