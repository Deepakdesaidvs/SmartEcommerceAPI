namespace SmartECommerceAPI.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public decimal? Discount { get; set; }   // Nullable type
}
