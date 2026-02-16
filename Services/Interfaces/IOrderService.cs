using SmartECommerceAPI.DTOs;

namespace SmartECommerceAPI.Services.Interfaces;

public interface IOrderService
{
    Task CreateOrderAsync(CreateOrderDto dto);
    Task<List<SalesReportDto>> GetSalesReportAsync();
}
