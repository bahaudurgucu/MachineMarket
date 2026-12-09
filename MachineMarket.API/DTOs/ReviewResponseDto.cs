using System;

namespace MachineMarket.API.DTOs;

public class ReviewResponseDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public string UserName { get; set; } = null!;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }

    // Yorum, istek yapan kullanıcıya mı ait
    public bool IsMine { get; set; }
}
