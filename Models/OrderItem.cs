using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaMania.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int? PizzaId { get; set; }
        public Pizza? Pizza { get; set; }
        public int? CustomPizzaId { get; set; }
        public CustomPizza? CustomPizza { get; set; }
        public int? ExtraId { get; set; }
        public Extra? Extra { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtMoment { get; set; }

        public virtual ICollection<OrderIngredient>? OrderIngredients { get; set; }
    }
}
