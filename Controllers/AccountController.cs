using Microsoft.AspNetCore.Mvc;
using _66050180NopparatSawatuea.Models;
using _66050180NopparatSawatuea.ViewModels;
using _66050180NopparatSawatuea.Models.db;

namespace _66050180NopparatSawatuea.Controllers;

public class AccountController : Controller
{
    private readonly Csi402Context _context;

    public AccountController(Csi402Context context)
    {
        _context = context;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(LoginViewModels data)
    {
        var user = _context.Users
            .FirstOrDefault(u => u.Email == data.Emailaddress && u.Pass == data.Password);

        if (user == null)
        {
            ViewBag.Error = "Email or Password incorrect";
            return View();
        }

        // เก็บข้อมูล session
        HttpContext.Session.SetInt32("UserId", user.UserId);
        HttpContext.Session.SetString("role", user.Role);
        HttpContext.Session.SetString("name", user.Name);

        // ใช้ avatar default ก่อน
        HttpContext.Session.SetString("avatar", "/images/avatar/default.png");

        if (user.Role == "admin" || user.Role == "staff")
        {
            return RedirectToAction("Dashboard", "Admin");
        }
        else
        {
            return RedirectToAction("Index", "Home");
        }
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(RegisterViewModels data)
    {
        var check = _context.Users
    .FirstOrDefault(x => x.Email == data.Email);

        if (check != null)
        {
            ViewBag.Error = "Email already exists";
            return View();
        }

        var u = new User();

        u.Name = data.Name;
        u.Surname = data.Lastname;
        u.Username = data.Username;
        u.Email = data.Email;
        u.Pass = data.Password;
        u.Address = data.Address;

        if (!string.IsNullOrEmpty(data.Date))
        {
            u.Birthdate = DateOnly.Parse(data.Date);
        }

        u.Role = "user";

        _context.Add(u);
        _context.SaveChanges();

        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}