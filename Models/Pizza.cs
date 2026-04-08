using System;
using System.Collections.Generic;

namespace PizzaMania.Models
{
    public class Pizza
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }
        public string? Description { get; set; }  // ДОБАВИТЬ ЭТУ СТРОКУ

        public virtual ICollection<PizzaIngredient>? PizzaIngredients { get; set; }
    }
}
