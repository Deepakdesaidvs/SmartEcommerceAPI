using SmartECommerceAPI.Models;
using SmartECommerceAPI.Repositories.Interfaces;

namespace SmartECommerceAPI.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly List<Order> _orders = new();

    public Task<List<Order>> GetAllAsync()
        => Task.FromResult(_orders);

    public Task AddAsync(Order order)
    {
        _orders.Add(order);
        return Task.CompletedTask;
    }
}
