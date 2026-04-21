using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace _66050180NopparatSawatuea.ViewModels
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public string Brand { get; set; }

        public decimal Price { get; set; }

        public int StockQty { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }


        // Category
        public int? CategoryId { get; set; }


        // Promotion
        public int? PromotionId { get; set; }

        public string? Image { get; set; }
        // Product Image
        public IFormFile? ImageFile { get; set; }


        // Dropdown Category
        public List<SelectListItem>? CategoryList { get; set; }


        // Dropdown Promotion
        public List<SelectListItem>? PromotionList { get; set; }

    }
}