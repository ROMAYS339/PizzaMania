using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaMania.Models
{
    public class OrderIngredient
    {
        public int Id { get; set; }
        public int OrderItemId { get; set; }
        public OrderItem? OrderItem { get; set; }
        public int IngredientId { get; set; }
        public Ingredient? Ingredient { get; set; }
        public decimal QuantityUsed { get; set; }
    }
}
