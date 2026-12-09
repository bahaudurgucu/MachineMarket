namespace MachineMarket.MVC.Models;

public class HomeCategoryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int ProductCount { get; set; }
}

public class HomeViewModel
{
    public List<HomeCategoryItem> Categories { get; set; } = new();
    public List<ProductDto> LatestProducts { get; set; } = new();
    public string? Error { get; set; }
}
