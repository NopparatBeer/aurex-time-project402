using System;
using System.Collections.Generic;

namespace _66050180NopparatSawatuea.Models.db
{
    public class Order
    {
        public int OrderId { get; set; }

        public int user_id { get; set; }

        public decimal Total { get; set; }

        public decimal PromotionDiscount { get; set; }

        public decimal CouponDiscount { get; set; }

        public string? CustomerName { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }

        public string? PaymentMethod { get; set; }

        public string? Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public User? User { get; set; }

        public List<OrderItem>? OrderItems { get; set; }
    }
}