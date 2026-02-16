namespace SmartECommerceAPI.DTOs;

public class SalesReportDto
{
    public DateTime Date { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
}
