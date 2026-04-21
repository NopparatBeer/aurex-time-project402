using System;

namespace _66050180NopparatSawatuea.Models.db
{
    public class Product
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public string Brand { get; set; }

        public decimal Price { get; set; }

        public int StockQty { get; set; }

        public string Description { get; set; }

        public string Image { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public int? CategoryId { get; set; }

        public int? PromotionId { get; set; }

        public Category Category { get; set; }

        public Promotion Promotion { get; set; }

        public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
    }
}