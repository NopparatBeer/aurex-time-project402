using Microsoft.AspNetCore.Mvc;
using _66050180NopparatSawatuea.Models.db;

namespace _66050180NopparatSawatuea.Controllers;

public class ProductController : Controller
{
    private readonly Csi402Context _context;

    public ProductController(Csi402Context context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var products = _context.Products
            .Where(p => p.Status == "active")
            .OrderByDescending(p => p.ProductId)
            .ToList();

        return View(products);
    }

    public IActionResult Search(string keyword)
    {
        var products = _context.Products
            .Where(p => p.ProductName.Contains(keyword))
            .ToList();

        ViewBag.Keyword = keyword;

        return View("ProductList", products);
    }

    public IActionResult Category(int id)
    {
        var products = _context.Products
            .Where(p => p.CategoryId == id)
            .ToList();
        Console.WriteLine("Category ID: " + id);

        var category = _context.Categories
            .FirstOrDefault(c => c.CategoryId == id);

        ViewBag.CategoryName = category?.CategoryName;

        return View("Index", products);
    }

    public IActionResult Detail(int id)
    {
        var product = _context.Products
            .FirstOrDefault(p => p.ProductId == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }
}