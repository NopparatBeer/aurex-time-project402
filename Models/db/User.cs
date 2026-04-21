using System;
using System.Collections.Generic;

namespace _66050180NopparatSawatuea.Models.db;

public partial class User
{
    public int UserId { get; set; }

    public string? Name { get; set; }

    public string? Surname { get; set; }

    public string? Username { get; set; }

    public string? Pass { get; set; }

    public string? Email { get; set; }

    public string? Role { get; set; }

    public DateOnly? Birthdate { get; set; }

    public string? Address { get; set; }
    
    public string? Phone { get; set; }

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    public string? Avatar { get; set; }
}
