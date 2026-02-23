using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MobileStore.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(200)]
        public string ShippingAddress { get; set; }

        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; } // e.g., Credit Card, PayPal

        [StringLength(20)]
        public string OrderStatus { get; set; } = "Pending"; // Pending, Shipped, Delivered, Cancelled

        public decimal TotalAmount { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
    }
}