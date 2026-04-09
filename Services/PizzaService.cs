using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using PizzaMania.Data;
using PizzaMania.Models;
using PizzaMania.Helpers;

namespace PizzaMania.Services
{
    public class PizzaService
    {
        private readonly PizzaDbContext _context;

        public PizzaService(PizzaDbContext context)
        {
            _context = context;
        }

        public List<Pizza> GetPizzas()
        {
            return _context.Pizzas.Include(p => p.PizzaIngredients).ToList();
        }

        public Pizza GetPizzaById(int id)
        {
            return _context.Pizzas.Include(p => p.PizzaIngredients).FirstOrDefault(p => p.Id == id);
        }

        public List<Ingredient> GetIngredients()
        {
            return _context.Ingredients.ToList();
        }

        public List<Extra> GetExtras()
        {
            return _context.Extras.ToList();
        }

        public Ingredient GetIngredientById(int id)
        {
            return _context.Ingredients.Find(id);
        }

        public decimal CalculateCustomPizzaPrice(Dictionary<int, decimal> ingredientsWithQuantities)
        {
            decimal total = AppConstants.BaseDoughPrice;
            foreach (var ing in ingredientsWithQuantities)
            {
                var ingredient = _context.Ingredients.Find(ing.Key);
                if (ingredient != null)
                {
                    total += ing.Value * 0.5m;
                }
            }
            return total;
        }
    }
}