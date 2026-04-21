using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _66050180NopparatSawatuea.Models.db;

public class CheckoutController : Controller
{
    private readonly Csi402Context _context;

    public CheckoutController(Csi402Context context)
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

        var cart = _context.Carts
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToList();

        if (!cart.Any())
            return Redirect("/Cart");

        var user = _context.Users.FirstOrDefault(u => u.UserId == userId);

        decimal subtotal = cart.Sum(i => i.Product.Price * i.Quantity);

        // PROMOTION
        decimal promotionDiscount = 0;
        string promotionName = "";

        var promotion = _context.Promotions
            .OrderByDescending(p => p.MinPurchase)
            .FirstOrDefault(p => subtotal >= p.MinPurchase);

        if (promotion != null)
        {
            promotionDiscount = promotion.DiscountValue ?? 0;
            promotionName = promotion.PromotionName;
        }

        // COUPON
        decimal couponDiscount = 0;
        string couponCode = "";

        var code = HttpContext.Session.GetString("ActiveCoupon");

        if (!string.IsNullOrEmpty(code))
        {
            var promo = _context.Promotions
                .FirstOrDefault(p => p.PromoCode == code);

            if (promo != null)
            {
                var userCoupon = _context.UserCoupons
                    .FirstOrDefault(x => x.UserId == userId
                    && x.PromotionId == promo.PromotionId);

                if (userCoupon != null && userCoupon.IsUsed == false)
                {
                    couponCode = promo.PromoCode;

                    if (promo.DiscountType == "percent")
                    {
                        couponDiscount = subtotal * ((promo.DiscountValue ?? 0) / 100);
                    }
                    else
                    {
                        couponDiscount = promo.DiscountValue ?? 0;
                    }
                }
            }
        }

        decimal total = subtotal - promotionDiscount - couponDiscount;

        ViewBag.User = user;
        ViewBag.Subtotal = subtotal;

        ViewBag.PromotionDiscount = promotionDiscount;
        ViewBag.PromotionName = promotionName;

        ViewBag.CouponDiscount = couponDiscount;
        ViewBag.CouponCode = couponCode;

        ViewBag.Total = total;

        return View(cart);
    }

    [HttpPost]
    public IActionResult PlaceOrder(string name, string phone, string address)
    {
        var userId = GetUserId();

        if (userId == null)
            return Redirect("/Account/Login");

        var cart = _context.Carts
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToList();

        if (!cart.Any())
            return Redirect("/Cart");

        decimal subtotal = cart.Sum(i => i.Product.Price * i.Quantity);

        // PROMOTION
        decimal promotionDiscount = 0;

        var promotion = _context.Promotions
            .OrderByDescending(p => p.MinPurchase)
            .FirstOrDefault(p => subtotal >= p.MinPurchase);

        if (promotion != null)
        {
            promotionDiscount = promotion.DiscountValue ?? 0;
        }

        // COUPON
        decimal couponDiscount = 0;
        string code = HttpContext.Session.GetString("ActiveCoupon");
        Promotion promo = null;

        if (!string.IsNullOrEmpty(code))
        {
            promo = _context.Promotions
                .FirstOrDefault(p => p.PromoCode == code);

            if (promo != null)
            {
                var userCoupon = _context.UserCoupons
                    .FirstOrDefault(x => x.UserId == userId
                    && x.PromotionId == promo.PromotionId
                    && x.IsUsed == false);

                if (userCoupon != null)
                {
                    if (promo.DiscountType == "percent")
                    {
                        couponDiscount = subtotal * ((promo.DiscountValue ?? 0) / 100);
                    }
                    else
                    {
                        couponDiscount = promo.DiscountValue ?? 0;
                    }

                    // MARK COUPON USED
                    userCoupon.IsUsed = true;
                    _context.UserCoupons.Update(userCoupon);
                }
            }
        }

        decimal total = subtotal - promotionDiscount - couponDiscount;

        var order = new Order
        {
            user_id = userId.Value,
            Total = total,
            PromotionDiscount = promotionDiscount,
            CouponDiscount = couponDiscount,
            CustomerName = name,
            Phone = phone,
            Address = address,
            Status = "Pending",
            CreatedAt = DateTime.Now
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        foreach (var item in cart)
        {
            var orderItem = new OrderItem
            {
                OrderId = order.OrderId,
                ProductId = item.ProductId,
                Price = item.Product.Price,
                Quantity = item.Quantity
            };

            _context.OrderItems.Add(orderItem);
        }

        _context.Carts.RemoveRange(cart);

        _context.SaveChanges();

        HttpContext.Session.Remove("ActiveCoupon");

        return Redirect("/MyOrders");
    }
}