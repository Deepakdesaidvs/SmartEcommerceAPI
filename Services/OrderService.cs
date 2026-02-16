using SmartECommerceAPI.DTOs;
using SmartECommerceAPI.Exceptions;
using SmartECommerceAPI.Models;
using SmartECommerceAPI.Repositories.Interfaces;
using SmartECommerceAPI.Services.Interfaces;

namespace SmartECommerceAPI.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly IProductRepository _productRepo;

    public OrderService(IOrderRepository orderRepo, IProductRepository productRepo)
    {
        _orderRepo = orderRepo;
        _productRepo = productRepo;
    }

    public async Task CreateOrderAsync(CreateOrderDto dto)
    {
        var product = await _productRepo.GetByIdAsync(dto.ProductId);

        if (product == null)
            throw new Exception("Product not found");

        if (product.Stock < dto.Quantity)
            throw new OutOfStockException("Not enough stock");

        product.Stock -= dto.Quantity;

        var order = new Order
        {
            Id = new Random().Next(1, 10000),
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            TotalAmount = product.Price * dto.Quantity,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _orderRepo.AddAsync(order);
    }

    public async Task<List<SalesReportDto>> GetSalesReportAsync()
    {
        var orders = await _orderRepo.GetAllAsync();

        return orders
            .GroupBy(o => o.CreatedAt.Date)
            .Select(g => new SalesReportDto
            {
                Date = g.Key,
                TotalOrders = g.Count(),
                TotalRevenue = g.Sum(x => x.TotalAmount)
            }).ToList();
    }
}
