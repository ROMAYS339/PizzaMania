using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaMania.Models
{
    public class CustomPizza
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public string? Name { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<CustomPizzaIngredient>? Ingredients { get; set; }
    }
}
