using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaMania.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public string? GuestName { get; set; }
        public string? GuestPhone { get; set; }
        public string? Address { get; set; }
        public DateTime DeliveryTime { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Status { get; set; } // New, Completed, Cancelled
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<OrderItem>? OrderItems { get; set; }
    }
}
