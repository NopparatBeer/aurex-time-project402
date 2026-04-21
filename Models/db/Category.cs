using System;
using System.Collections.Generic;

namespace _66050180NopparatSawatuea.Models.db
{
    public class Category
    {
        public int? CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public string? Status { get; set; }

        public DateTime? CreatedAt { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}