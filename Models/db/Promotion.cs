using System;
using System.Collections.Generic;

namespace _66050180NopparatSawatuea.Models.db
{
    public class Promotion
    {
        public int PromotionId { get; set; }

        public string? PromotionName { get; set; }

        public string? PromotionType { get; set; }

        public string? DiscountType { get; set; }

        public decimal? DiscountValue { get; set; }

        public decimal? MinPurchase { get; set; }

        public string? PromoCode { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();

        public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
    }
}