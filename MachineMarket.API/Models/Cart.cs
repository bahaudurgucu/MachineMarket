using System;

namespace MachineMarket.API.Models;

public class Cart
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public ApplicationUser? User { get; set; }
    public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
}
