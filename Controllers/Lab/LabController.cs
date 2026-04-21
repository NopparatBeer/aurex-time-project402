using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using _66050180NopparatSawatuea.Models;
using _66050180NopparatSawatuea.ViewModels;
using _66050180NopparatSawatuea.Models.db;

namespace _66050180NopparatSawatuea.Controllers.Lab;

public class LabController : Controller
{
    private readonly Csi402Context _context;

    public LabController(Csi402Context context)
    {
        _context = context;
    }

    public IActionResult Lab04()
    {
        return View();
    }

    public IActionResult Lab05()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Lab05(LabUserViewModels data)
    {
        return RedirectToAction("Lab052", new
        {
            UserId = data.UserId,
            Name = data.Name,
            LastName = data.LastName
        });
    }

    public IActionResult Lab052(string UserId, string Name, string LastName)
    {
        ViewBag.UserId = UserId;
        ViewBag.Name = Name;
        ViewBag.LastName = LastName;
        return View();
    }

    public IActionResult Lab9()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Lab9(Lab9 data)
    {
        var u = new Labstudent();

        u.StdId = data.UserId;
        u.StdName = data.Name;
        u.StdLastname = data.Lastname;
        u.StdPassword = data.Password;

        _context.Add(u);
        _context.SaveChanges();

        return RedirectToAction("Lab9");
    }

    public IActionResult Lab10(int UID)
    {
        var check = _context.Users.FirstOrDefault(u => u.UserId == UID);
        return View(check);
    }

    [HttpPost]
    public IActionResult Lab10(User data)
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
            user.Birthdate = data.Birthdate;

            _context.SaveChanges();
        }

        return RedirectToAction("Lab10");
    }

    public IActionResult Lab10D(int UID)
    {
        var user = _context.Users.FirstOrDefault(u => u.UserId == UID);

        if (user != null)
        {
            _context.Remove(user);
            _context.SaveChanges();
        }

        return RedirectToAction("Lab10");
    }
}