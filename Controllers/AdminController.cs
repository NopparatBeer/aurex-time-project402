using Microsoft.AspNetCore.Mvc;
using _66050180NopparatSawatuea.Models.db;
using _66050180NopparatSawatuea.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Linq;

namespace _66050180NopparatSawatuea.Controllers;

public class AdminController : Controller
{
    private readonly Csi402Context _context;

    public AdminController(Csi402Context context)
    {
        _context = context;
    }

    // public IActionResult Dashboard()
    // {
    //     // USERS

    //     var totalUsers = _context.Users.Count();

    //     var totalAdmin = _context.Users
    //         .Where(u => u.Role == "admin")
    //         .Count();

    //     var totalStaff = _context.Users
    //         .Where(u => u.Role == "staff")
    //         .Count();

    //     var totalUser = _context.Users
    //         .Where(u => u.Role == "user")
    //         .Count();


    //     // PRODUCTS

    //     var totalProducts = _context.Products.Count();

    //     var lowStock = _context.Products
    //         .Where(p => p.StockQty <= 2)
    //         .Count();


    //     // PROMOTIONS

    //     var activePromo = _context.Promotions
    //         .Where(p => p.StartDate <= DateTime.Now
    //                  && p.EndDate >= DateTime.Now)
    //         .Count();


    //     // VIEWBAG

    //     ViewBag.TotalUsers = totalUsers;
    //     ViewBag.TotalAdmin = totalAdmin;
    //     ViewBag.TotalStaff = totalStaff;
    //     ViewBag.TotalUser = totalUser;

    //     ViewBag.TotalProducts = totalProducts;
    //     ViewBag.LowStock = lowStock;
    //     ViewBag.ActivePromo = activePromo;


    //     // RECENT USERS

    //     ViewBag.RecentUsers = _context.Users
    //         .OrderByDescending(x => x.UserId)
    //         .Take(5)
    //         .ToList();


    //     return View();
    // }

    public IActionResult Dashboard()
    {
        // USERS

        var totalUsers = _context.Users.Count();

        var totalAdmin = _context.Users
            .Where(u => u.Role == "admin")
            .Count();

        var totalStaff = _context.Users
            .Where(u => u.Role == "staff")
            .Count();

        var totalUser = _context.Users
            .Where(u => u.Role == "user")
            .Count();


        // PRODUCTS

        var totalProducts = _context.Products.Count();

        var lowStock = _context.Products
            .Where(p => p.StockQty <= 2)
            .Count();


        // PROMOTIONS

        var activePromo = _context.Promotions
            .Where(p => p.StartDate <= DateTime.Now
                     && p.EndDate >= DateTime.Now)
            .Count();


        // ORDERS

        var totalOrders = _context.Orders.Count();

        var pendingOrders = _context.Orders
            .Where(o => o.Status == "Pending")
            .Count();

        var totalRevenue = _context.Orders
            .Where(o => o.Status != "Cancelled")
            .Sum(o => (decimal?)o.Total) ?? 0;


        // RECENT USERS

        var recentUsers = _context.Users
            .OrderByDescending(x => x.UserId)
            .Take(5)
            .ToList();


        // RECENT ORDERS

        var recentOrders = _context.Orders
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .ToList();


        // TOP SELLING PRODUCTS

        var topProducts = _context.OrderItems
            .GroupBy(i => i.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                TotalSold = g.Sum(x => x.Quantity)
            })
            .OrderByDescending(x => x.TotalSold)
            .Take(5)
            .Join(_context.Products,
                g => g.ProductId,
                p => p.ProductId,
                (g, p) => new
                {
                    p.ProductName,
                    g.TotalSold
                })
            .ToList();


        // VIEWBAG

        ViewBag.TotalUsers = totalUsers;
        ViewBag.TotalAdmin = totalAdmin;
        ViewBag.TotalStaff = totalStaff;
        ViewBag.TotalUser = totalUser;

        ViewBag.TotalProducts = totalProducts;
        ViewBag.LowStock = lowStock;
        ViewBag.ActivePromo = activePromo;

        ViewBag.TotalOrders = totalOrders;
        ViewBag.PendingOrders = pendingOrders;
        ViewBag.TotalRevenue = totalRevenue;

        ViewBag.RecentUsers = recentUsers;
        ViewBag.RecentOrders = recentOrders;
        ViewBag.TopProducts = topProducts;

        return View();
    }

    public IActionResult AddUser()
    {
        return View("ManageUser/AddUser");
    }

    [HttpPost]
    public IActionResult AddUser(User u)
    {
        _context.Users.Add(u);
        _context.SaveChanges();

        return RedirectToAction("UserList");
    }

    public IActionResult UserList()
    {
        var users = _context.Users.ToList();
        return View("ManageUser/UserList", users);
    }

    public IActionResult EditUser(int id)
    {
        var user = _context.Users.FirstOrDefault(u => u.UserId == id);
        return View("ManageUser/EditUser", user);
    }

    [HttpPost]
    public IActionResult EditUser(User data)
    {
        var user = _context.Users.FirstOrDefault(u => u.UserId == data.UserId);

        if (user != null)
        {
            user.Name = data.Name;
            user.Surname = data.Surname;
            user.Username = data.Username;
            user.Pass = data.Pass;
            user.Email = data.Email;
            user.Role = data.Role;
            user.Address = data.Address;
            user.Phone = data.Phone;

            _context.SaveChanges();
        }

        return RedirectToAction("UserList");
    }

    public IActionResult DeleteUser(int id)
    {
        var user = _context.Users.FirstOrDefault(u => u.UserId == id);

        if (user != null)
        {
            _context.Users.Remove(user);
            _context.SaveChanges();
        }

        return RedirectToAction("UserList");
    }

    public IActionResult ProductList()
    {
        var products = _context.Products
            .Include(p => p.Category)
            .OrderByDescending(p => p.ProductId)
            .ToList();

        ViewBag.Categories = _context.Categories.ToList();

        return View("Products/ProductList", products);
    }

    public IActionResult AddProduct()
    {
        var vm = new ProductViewModel();

        vm.CategoryList = _context.Categories
            .Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            }).ToList();

        vm.PromotionList = _context.Promotions
            .Select(p => new SelectListItem
            {
                Value = p.PromotionId.ToString(),
                Text = p.PromotionName
            }).ToList();

        return View("Products/AddProduct", vm);
    }

    [HttpPost]
    public IActionResult AddProduct(ProductViewModel data)
    {
        string fileName = "";

        if (data.ImageFile != null)
        {
            string folder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/images/products"
            );

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string path = Path.Combine(folder, data.ImageFile.FileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                data.ImageFile.CopyTo(stream);
            }

            fileName = data.ImageFile.FileName;
        }

        Product p = new Product
        {
            ProductName = data.ProductName,
            Brand = data.Brand,
            Price = data.Price,
            StockQty = data.StockQty,
            Description = data.Description,
            Image = fileName,
            Status = data.Status,
            CategoryId = data.CategoryId,
            PromotionId = data.PromotionId,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        _context.Products.Add(p);
        _context.SaveChanges();

        return RedirectToAction("ProductList");
    }
    public IActionResult EditProduct(int id)
    {
        var product = _context.Products
            .FirstOrDefault(p => p.ProductId == id);

        if (product == null)
            return RedirectToAction("ProductList");

        var vm = new ProductViewModel
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Brand = product.Brand,
            Price = product.Price,
            StockQty = product.StockQty,
            Description = product.Description,
            Status = product.Status,
            CategoryId = product.CategoryId,
            PromotionId = product.PromotionId,
            Image = product.Image
        };

        vm.CategoryList = _context.Categories
            .Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            }).ToList();

        vm.PromotionList = _context.Promotions
            .Select(p => new SelectListItem
            {
                Value = p.PromotionId.ToString(),
                Text = p.PromotionName
            }).ToList();

        return View("Products/EditProduct", vm);
    }

    [HttpPost]
    public IActionResult EditProduct(ProductViewModel data)
    {
        var p = _context.Products
            .FirstOrDefault(x => x.ProductId == data.ProductId);

        if (p != null)
        {
            p.ProductName = data.ProductName;
            p.Brand = data.Brand;
            p.Price = data.Price;
            p.StockQty = data.StockQty;
            p.Description = data.Description;
            p.Status = data.Status;
            p.CategoryId = data.CategoryId;
            p.PromotionId = data.PromotionId;
            p.UpdatedAt = DateTime.Now;

            // ⭐ ถ้ามีการอัพโหลดรูปใหม่
            if (data.ImageFile != null)
            {
                string folder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/products"
                );

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(data.ImageFile.FileName);

                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    data.ImageFile.CopyTo(stream);
                }

                p.Image = fileName;
            }

            _context.SaveChanges();
        }

        return RedirectToAction("ProductList");
    }

    public IActionResult DeleteProduct(int id)
    {
        var p = _context.Products
            .FirstOrDefault(x => x.ProductId == id);

        if (p != null)
        {
            // เช็คว่ามีชื่อรูปหรือไม่
            if (!string.IsNullOrEmpty(p.Image))
            {
                string imagePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/products",
                    p.Image
                );

                // ⭐ เช็คว่าไฟล์มีอยู่จริงก่อนลบ
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            // ลบข้อมูลสินค้า
            _context.Products.Remove(p);
            _context.SaveChanges();
        }

        return RedirectToAction("ProductList");
    }

    // ================= PROMOTION =================

    public IActionResult PromotionList()
    {
        var promotions = _context.Promotions
            .OrderByDescending(p => p.PromotionId)
            .ToList();

        return View("Promotions/PromotionList", promotions);
    }

    public IActionResult AddPromotion()
    {
        return View("Promotions/AddPromotion");
    }

    [HttpPost]
    public IActionResult AddPromotion(Promotion data)
    {
        _context.Promotions.Add(data);
        _context.SaveChanges();

        return RedirectToAction("PromotionList");
    }

    public IActionResult EditPromotion(int id)
    {
        var p = _context.Promotions
            .FirstOrDefault(x => x.PromotionId == id);

        if (p == null)
            return RedirectToAction("PromotionList");

        return View("Promotions/EditPromotion", p);
    }

    [HttpPost]
    public IActionResult EditPromotion(Promotion data)
    {
        var p = _context.Promotions
            .FirstOrDefault(x => x.PromotionId == data.PromotionId);

        if (p != null)
        {
            p.PromotionName = data.PromotionName;
            p.PromotionType = data.PromotionType;
            p.DiscountType = data.DiscountType;
            p.DiscountValue = data.DiscountValue;
            p.MinPurchase = data.MinPurchase;
            p.PromoCode = data.PromoCode;
            p.StartDate = data.StartDate;
            p.EndDate = data.EndDate;

            _context.SaveChanges();
        }

        return RedirectToAction("PromotionList");
    }

    public IActionResult DeletePromotion(int id)
    {
        var p = _context.Promotions
            .FirstOrDefault(x => x.PromotionId == id);

        if (p != null)
        {
            _context.Promotions.Remove(p);
            _context.SaveChanges();
        }

        return RedirectToAction("PromotionList");
    }

    public IActionResult CategoryList()
    {
        var categories = _context.Categories
            .OrderByDescending(c => c.CategoryId)
            .Select(c => new CategoryViewModel
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description,
                ImageUrl = c.ImageUrl,
                Status = c.Status,
                CreatedAt = c.CreatedAt
            })
            .ToList();

        return View("Category/CategoryList", categories);
    }

    public IActionResult AddCategory()
    {
        return View("Category/AddCategory");
    }

    [HttpPost]
    public IActionResult AddCategory(Category data, IFormFile ImageFile)
    {
        string fileName = "";

        if (ImageFile != null)
        {
            string folder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/images/categories"
            );

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            fileName = Guid.NewGuid().ToString() +
                       Path.GetExtension(ImageFile.FileName);

            string path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                ImageFile.CopyTo(stream);
            }
        }

        data.ImageUrl = fileName;
        data.CreatedAt = DateTime.Now;

        _context.Categories.Add(data);
        _context.SaveChanges();

        return RedirectToAction("CategoryList");
    }

    public IActionResult EditCategory(int id)
    {
        var c = _context.Categories
            .FirstOrDefault(x => x.CategoryId == id);

        return View("Category/EditCategory", c);
    }

    [HttpPost]
    public IActionResult EditCategory(Category data, IFormFile ImageFile)
    {
        var c = _context.Categories
            .FirstOrDefault(x => x.CategoryId == data.CategoryId);

        if (c != null)
        {
            c.CategoryName = data.CategoryName;
            c.Description = data.Description;
            c.Status = data.Status;

            if (ImageFile != null)
            {
                string folder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/categories"
                );

                // ===== ลบรูปเก่า =====
                if (!string.IsNullOrEmpty(c.ImageUrl))
                {
                    string oldPath = Path.Combine(folder, c.ImageUrl);

                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                // ===== upload รูปใหม่ =====
                string fileName = Guid.NewGuid().ToString() +
                                  Path.GetExtension(ImageFile.FileName);

                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                c.ImageUrl = fileName;
            }

            _context.SaveChanges();
        }

        return RedirectToAction("CategoryList");
    }

    public IActionResult DeleteCategory(int id)
    {
        var c = _context.Categories
            .FirstOrDefault(x => x.CategoryId == id);

        if (c != null)
        {
            // path โฟลเดอร์รูป
            string folder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/images/categories"
            );

            // path รูปที่จะลบ
            if (!string.IsNullOrEmpty(c.ImageUrl))
            {
                string imagePath = Path.Combine(folder, c.ImageUrl);

                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            // ลบ category ใน DB
            _context.Categories.Remove(c);
            _context.SaveChanges();
        }

        return RedirectToAction("CategoryList");
    }

    /* ======================
       ORDER LIST
   ====================== */

    public IActionResult Index()
    {
        return View("~/Views/Admin/Index.cshtml");
    }


    /* ======================
       ORDER LIST
    ====================== */

    public IActionResult Orders()
    {
        var orders = _context.Orders
            .Include(o => o.User)
            .OrderByDescending(o => o.CreatedAt)
            .ToList();

        return View("~/Views/Admin/Orders/Index.cshtml", orders);
    }


    /* ======================
       ORDER DETAIL
    ====================== */

    public IActionResult OrderDetail(int id)
    {
        var order = _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(i => i.Product)
            .FirstOrDefault(o => o.OrderId == id);

        if (order == null)
        {
            return NotFound();
        }

        return View("~/Views/Admin/Orders/Detail.cshtml", order);
    }


    /* ======================
       CHANGE STATUS
    ====================== */

    public IActionResult ChangeOrderStatus(int id, string status)
    {
        var order = _context.Orders.FirstOrDefault(o => o.OrderId == id);

        if (order != null)
        {
            order.Status = status;
            _context.SaveChanges();
        }

        return RedirectToAction("Orders");
    }


}