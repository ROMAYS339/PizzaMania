using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaMania.Models
{
    public class PizzaIngredient
    {
        public int PizzaId { get; set; }
        public Pizza? Pizza { get; set; }
        public int IngredientId { get; set; }
        public Ingredient? Ingredient { get; set; }
        public decimal Quantity { get; set; }
    }
}
