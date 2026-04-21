using Microsoft.AspNetCore.Mvc;
using _66050180NopparatSawatuea.Models.db;

namespace _66050180NopparatSawatuea.Controllers;

public class HomeController : Controller
{
    private readonly Csi402Context _context;

    public HomeController(Csi402Context context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        // ดึงสินค้า 8 ตัวแรก
        var products = _context.Products
            .Where(p => p.Status == "active")
            .OrderByDescending(p => p.ProductId)
            .Take(8)
            .ToList();

        // ดึง category
        var categories = _context.Categories
            .Where(c => c.Status == "active")
            .ToList();

        ViewBag.Products = products;
        ViewBag.Categories = categories;

        return View();
    }
}