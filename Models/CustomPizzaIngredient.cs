using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaMania.Models
{
    public class CustomPizzaIngredient
    {
        public int CustomPizzaId { get; set; }
        public CustomPizza? CustomPizza { get; set; }
        public int IngredientId { get; set; }
        public Ingredient? Ingredient { get; set; }
        public decimal Quantity { get; set; }
    }
}
