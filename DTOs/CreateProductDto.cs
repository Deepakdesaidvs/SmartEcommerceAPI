namespace SmartECommerceAPI.DTOs;

public class CreateProductDto
{
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public decimal? Discount { get; set; }
}
