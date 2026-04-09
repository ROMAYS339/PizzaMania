using System;
using System.Collections.Generic;

namespace PizzaMania.Models
{
    public class CustomPizza
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }

        // ДОБАВИТЬ ЭТО СВОЙСТВО
        public virtual ICollection<CustomPizzaIngredient> CustomPizzaIngredients { get; set; } = new List<CustomPizzaIngredient>();
    }
}