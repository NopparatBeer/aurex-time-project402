// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using _66050180NopparatSawatuea.Models;
// using _66050180NopparatSawatuea.Models.db;

// namespace _66050180NopparatSawatuea.Controllers;

// public class UserController : Controller
// {
//     private readonly Csi402Context _context;

//     public UserController(Csi402Context context)
//     {
//         _context = context;
//     }

//     // แสดง Users ทั้งหมด
//     public async Task<IActionResult> UserList()
//     {
//         var users = await _context.Users.ToListAsync();
//         return View(users);
//     }

//     // เปิดหน้าแก้ไข
//     public IActionResult EditUser(int UID)
//     {
//         var user = _context.Users.FirstOrDefault(u => u.UserId == UID);
//         return View(user);
//     }

//     // บันทึกการแก้ไข
//     [HttpPost]
//     public IActionResult EditUser(User data)
//     {
//         var user = _context.Users.FirstOrDefault(u => u.UserId == data.UserId);

//         if (user != null)
//         {
//             user.Name = data.Name;
//             user.Surname = data.Surname;
//             user.Username = data.Username;
//             user.Pass = data.Pass;
//             user.Email = data.Email;
//             user.Role = data.Role;
//             user.Address = data.Address;
//             user.Birthdate = data.Birthdate;

//             _context.SaveChanges();
//         }

//         return RedirectToAction("UserList");
//     }

//     // ลบ User
//     public IActionResult DeleteUser(int UID)
//     {
//         var user = _context.Users.FirstOrDefault(u => u.UserId == UID);

//         if (user != null)
//         {
//             _context.Users.Remove(user);
//             _context.SaveChanges();
//         }

//         return RedirectToAction("UserList");
//     }
// }

using Microsoft.AspNetCore.Mvc;
using _66050180NopparatSawatuea.Models.db;

public class ProfileController : Controller
{
    private readonly Csi402Context _context;

    public ProfileController(Csi402Context context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var userId = HttpContext.Session.GetInt32("UserId");

        if (userId == null)
            return Redirect("/Account/Login");

        var user = _context.Users.FirstOrDefault(x => x.UserId == userId);

        return View(user);
    }

    [HttpPost]
    public IActionResult Update(User model, IFormFile avatarFile, string CurrentPassword, string NewPassword)
    {
        var user = _context.Users.FirstOrDefault(x => x.UserId == model.UserId);

        if (user == null)
            return Redirect("/");

        user.Name = model.Name;
        user.Surname = model.Surname;
        user.Email = model.Email;
        user.Phone = model.Phone;
        user.Address = model.Address;
        user.Birthdate = model.Birthdate;

        if (avatarFile != null)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(avatarFile.FileName);

            var path = Path.Combine(Directory.GetCurrentDirectory(),
                "wwwroot/images/avatar", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                avatarFile.CopyTo(stream);
            }

            user.Avatar = "/images/avatar/" + fileName;

            HttpContext.Session.SetString("avatar", user.Avatar);
        }

        if (!string.IsNullOrEmpty(NewPassword))
        {
            if (user.Pass == CurrentPassword)
            {
                user.Pass = NewPassword;
            }
        }

        _context.SaveChanges();

        return Redirect("/Profile");
    }
}