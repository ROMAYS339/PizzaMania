using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaMania.Models
{
    public class Ingredient
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Stock { get; set; } // остаток
        public string? Unit { get; set; } // "г", "мл", "шт"
    }
}
