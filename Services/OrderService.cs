using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using PizzaMania.Data;
using PizzaMania.Models;
using PizzaMania.Helpers;

namespace PizzaMania.Services
{
    public class OrderService
    {
        private readonly PizzaDbContext _context;

        public OrderService(PizzaDbContext context)
        {
            _context = context;
        }

        public bool CreateOrder(string address, DateTime deliveryTime, string phone,
            List<(int? pizzaId, int? customPizzaId, int? extraId, int quantity, decimal price)> items)
        {
            if (!ValidationHelper.IsValidAddress(address))
                return false;

            if (!ValidationHelper.IsValidDeliveryTime(deliveryTime))
                return false;

            if (!ValidationHelper.IsValidPhone(phone))
                return false;

            if (items == null || items.Count == 0)
                return false;

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var order = new Order
                {
                    UserId = Session.CurrentUser?.Id,
                    GuestName = Session.CurrentUser == null ? "Гость" : null,
                    GuestPhone = Session.CurrentUser == null ? ValidationHelper.FormatPhone(phone) : null,
                    Address = address,
                    DeliveryTime = deliveryTime,
                    TotalAmount = items.Sum(i => i.price * i.quantity),
                    Status = AppConstants.OrderStatusNew,
                    CreatedAt = DateTime.Now
                };
                _context.Orders.Add(order);
                _context.SaveChanges();

                foreach (var item in items)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        PizzaId = item.pizzaId,
                        CustomPizzaId = item.customPizzaId,
                        ExtraId = item.extraId,
                        Quantity = item.quantity,
                        PriceAtMoment = item.price
                    };
                    _context.OrderItems.Add(orderItem);
                    _context.SaveChanges();

                    if (item.pizzaId.HasValue)
                    {
                        var pizza = _context.Pizzas
                            .Include(p => p.PizzaIngredients)
                            .ThenInclude(pi => pi.Ingredient)
                            .First(p => p.Id == item.pizzaId);

                        foreach (var pi in pizza.PizzaIngredients)
                        {
                            var ing = pi.Ingredient;
                            if (ing == null) continue;

                            decimal used = pi.Quantity * item.quantity;
                            ing.Stock -= used;

                            _context.OrderIngredients.Add(new OrderIngredient
                            {
                                OrderItemId = orderItem.Id,
                                IngredientId = pi.IngredientId,
                                QuantityUsed = used
                            });
                        }
                    }
                    else if (item.customPizzaId.HasValue)
                    {
                        var customIngredients = _context.CustomPizzaIngredients
                            .Include(ci => ci.Ingredient)
                            .Where(ci => ci.CustomPizzaId == item.customPizzaId)
                            .ToList();

                        foreach (var ci in customIngredients)
                        {
                            var ing = ci.Ingredient;
                            if (ing == null) continue;

                            decimal used = ci.Quantity * item.quantity;
                            ing.Stock -= used;

                            _context.OrderIngredients.Add(new OrderIngredient
                            {
                                OrderItemId = orderItem.Id,
                                IngredientId = ci.IngredientId,
                                QuantityUsed = used
                            });
                        }
                    }
                }

                _context.SaveChanges();
                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public List<Order> GetAllOrders()
        {
            return _context.Orders.Include(o => o.User).Include(o => o.OrderItems).ToList();
        }

        public List<Order> GetUserOrders(int userId)
        {
            return _context.Orders.Where(o => o.UserId == userId).Include(o => o.OrderItems).ToList();
        }

        public bool UpdateOrderStatus(int orderId, string newStatus)
        {
            if (newStatus != AppConstants.OrderStatusNew &&
                newStatus != AppConstants.OrderStatusCompleted &&
                newStatus != AppConstants.OrderStatusCancelled)
                return false;

            var order = _context.Orders.Find(orderId);
            if (order == null) return false;

            order.Status = newStatus;
            _context.SaveChanges();
            return true;
        }
    }
}