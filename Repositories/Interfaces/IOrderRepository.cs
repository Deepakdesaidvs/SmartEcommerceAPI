using SmartECommerceAPI.Models;

namespace SmartECommerceAPI.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync();
    Task AddAsync(Order order);
}
