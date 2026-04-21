using System;

namespace _66050180NopparatSawatuea.Models.db
{
    public class Cart
    {
        public int CartId { get; set; }

        public int UserId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public int? PromotionId { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation Properties
        public virtual Product Product { get; set; }

        public virtual User User { get; set; }

        public virtual Promotion Promotion { get; set; }
    }
}