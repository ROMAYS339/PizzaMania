using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace PizzaMania.Helpers
{
    public static class ValidationHelper
    {
        // Проверка имени пользователя
        public static bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            if (username.Length < 2 || username.Length > 30)
                return false;

            // Только буквы, цифры и подчёркивание
            return Regex.IsMatch(username, @"^[a-zA-Zа-яА-Я0-9_]+$");
        }

        // Проверка телефона (российские номера)
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Удаляем все нецифровые символы
            string digits = Regex.Replace(phone, @"[^\d]", "");

            // Проверяем длину (10 или 11 цифр)
            if (digits.Length == 11 && (digits.StartsWith("7") || digits.StartsWith("8")))
            {
                return true;
            }
            if (digits.Length == 10)
            {
                return true;
            }

            return false;
        }

        // Проверка email
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // Проверка адреса доставки
        public static bool IsValidAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return false;

            if (address.Length < 5 || address.Length > 200)
                return false;

            return true;
        }

        // Проверка времени доставки
        public static bool IsValidDeliveryTime(DateTime deliveryTime)
        {
            // Не раньше чем через 30 минут и не позже чем через 7 дней
            DateTime minTime = DateTime.Now.AddMinutes(30);
            DateTime maxTime = DateTime.Now.AddDays(7);

            return deliveryTime >= minTime && deliveryTime <= maxTime;
        }

        // Проверка количества
        public static bool IsValidQuantity(int quantity, int min = 1, int max = 99)
        {
            return quantity >= min && quantity <= max;
        }

        // Проверка цены
        public static bool IsValidPrice(decimal price, decimal min = 0, decimal max = 10000)
        {
            return price >= min && price <= max;
        }

        // Форматирование телефона для отображения
        public static string FormatPhone(string phone)
        {
            string digits = Regex.Replace(phone, @"[^\d]", "");

            if (digits.Length == 11 && digits.StartsWith("7"))
            {
                return $"+7 ({digits.Substring(1, 3)}) {digits.Substring(4, 3)}-{digits.Substring(7, 2)}-{digits.Substring(9, 2)}";
            }
            if (digits.Length == 11 && digits.StartsWith("8"))
            {
                digits = "7" + digits.Substring(1);
                return $"+7 ({digits.Substring(1, 3)}) {digits.Substring(4, 3)}-{digits.Substring(7, 2)}-{digits.Substring(9, 2)}";
            }
            if (digits.Length == 10)
            {
                return $"+7 ({digits.Substring(0, 3)}) {digits.Substring(3, 3)}-{digits.Substring(6, 2)}-{digits.Substring(8, 2)}";
            }

            return phone;
        }
    }
}
