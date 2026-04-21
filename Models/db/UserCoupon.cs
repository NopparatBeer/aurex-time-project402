using System;

namespace _66050180NopparatSawatuea.Models.db
{
    public class UserCoupon
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int PromotionId { get; set; }

        public bool IsUsed { get; set; }

        public DateTime CreatedAt { get; set; }

        public User User { get; set; }

        public Promotion Promotion { get; set; }
    }
}