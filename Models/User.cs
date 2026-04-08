using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace PizzaMania.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? PasswordHash { get; set; }
        public string? Role { get; set; } // "Admin" или "Client"
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        public virtual ICollection<CustomPizza> CustomPizzas { get; set; } = new List<CustomPizza>();
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }

}
