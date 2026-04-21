using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using _66050180NopparatSawatuea.Models.db;
using System.Linq;
using System.Collections.Generic;

public class CartController : Controller
{
    private readonly Csi402Context _context;

    public CartController(Csi402Context context)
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
        {
            return RedirectToAction("Login", "Account");
        }

        var cartItems = _context.Carts
            .Include(c => c.Product)
            .Where(c => c.UserId == userId.Value)
            .ToList();

        decimal subtotal = cartItems.Sum(x => x.Product.Price * x.Quantity);

        var (promoDiscount, promoMessage) = CalculatePromotion(subtotal);
        decimal couponDiscount = GetCouponDiscount(subtotal);

        ViewBag.Subtotal = subtotal;
        ViewBag.PromoDiscount = promoDiscount;
        ViewBag.CouponDiscount = couponDiscount;
        ViewBag.Total = subtotal - promoDiscount - couponDiscount;
        ViewBag.PromoMessage = promoMessage;
        ViewBag.Promotions = _context.Promotions.ToList();

        return View(cartItems);
    }

    public IActionResult Add(int id)
    {
        var userId = GetUserId();

        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var cartItem = _context.Carts
            .FirstOrDefault(c => c.ProductId == id && c.UserId == userId.Value);

        if (cartItem == null)
        {
            Cart cart = new Cart
            {
                UserId = userId.Value,
                ProductId = id,
                Quantity = 1
            };

            _context.Carts.Add(cart);
        }
        else
        {
            cartItem.Quantity += 1;
        }

        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult Increase(int id)
    {
        var cart = _context.Carts.FirstOrDefault(c => c.CartId == id);

        if (cart != null)
        {
            cart.Quantity++;
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    public IActionResult Decrease(int id)
    {
        var cart = _context.Carts.FirstOrDefault(c => c.CartId == id);

        if (cart != null)
        {
            if (cart.Quantity > 1)
            {
                cart.Quantity--;
            }

            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    public IActionResult Remove(int id)
    {
        var cart = _context.Carts.FirstOrDefault(c => c.CartId == id);

        if (cart != null)
        {
            _context.Carts.Remove(cart);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }

    // APPLY COUPON
    [HttpPost]
    public IActionResult ApplyPromo(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            TempData["CouponMessage"] = "Please enter coupon code";
            return RedirectToAction("Index");
        }

        code = code.Trim();

        var promo = _context.Promotions
            .FirstOrDefault(p => p.PromoCode == code);

        if (promo == null || string.IsNullOrEmpty(promo.PromoCode))
        {
            TempData["CouponMessage"] = "Invalid coupon code";
            return RedirectToAction("Index");
        }

        // เช็คว่าเคยใช้แล้วหรือยัง
        var usedCoupons = HttpContext.Session.GetString("UsedCoupons") ?? "";
        List<string> usedList = usedCoupons
            .Split(',', System.StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        if (usedList.Contains(code))
        {
            TempData["CouponMessage"] = "Coupon already used";
            return RedirectToAction("Index");
        }

        usedList.Add(code);

        HttpContext.Session.SetString("UsedCoupons", string.Join(",", usedList));
        HttpContext.Session.SetString("ActiveCoupon", code);

        TempData["CouponMessage"] = $"Coupon {code} applied";

        return RedirectToAction("Index");
    }

    private (decimal discount, string message) CalculatePromotion(decimal subtotal)
    {
        decimal discount = 0;
        string message = "";

        var promotions = _context.Promotions
            .Where(p => p.PromotionType == "min_purchase")
            .OrderBy(p => p.MinPurchase)
            .ToList();

        foreach (var promo in promotions)
        {
            if (subtotal >= promo.MinPurchase)
            {
                discount = promo.DiscountValue ?? 0;
                message = $"โปรโมชั่น {promo.PromotionName}";
            }
        }

        return (discount, message);
    }

    private decimal GetCouponDiscount(decimal subtotal)
    {
        var code = HttpContext.Session.GetString("ActiveCoupon");

        if (string.IsNullOrEmpty(code))
            return 0;

        var promo = _context.Promotions
            .FirstOrDefault(p => p.PromoCode == code);

        if (promo == null)
            return 0;

        if (promo.DiscountType == "percent")
        {
            return subtotal * ((promo.DiscountValue ?? 0) / 100);
        }

        if (promo.DiscountType == "amount")
        {
            return promo.DiscountValue ?? 0;
        }

        return 0;
    }

    [HttpPost]
    public IActionResult RemoveCoupon()
    {
        HttpContext.Session.Remove("ActiveCoupon");
        TempData["CouponMessage"] = "Coupon removed";
        return RedirectToAction("Index");
    }
}