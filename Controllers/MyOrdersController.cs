using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _66050180NopparatSawatuea.Models.db;
using System.Linq;

public class MyOrdersController : Controller
{
    private readonly Csi402Context _context;

    public MyOrdersController(Csi402Context context)
    {
        _context = context;
    }

    private int? GetUserId()
    {
        return HttpContext.Session.GetInt32("UserId");
    }

    public IActionResult Index()
    {
        var userId = GetUserId();

        if (userId == null)
            return Redirect("/Account/Login");

        var orders = _context.Orders
            .Where(o => o.user_id == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToList();

        return View(orders);
    }

    public IActionResult Detail(int id)
    {
        var order = _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(i => i.Product)
            .FirstOrDefault(o => o.OrderId == id);

        return View(order);
    }
}