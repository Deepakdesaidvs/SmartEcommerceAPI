using SmartECommerceAPI.Models;
using SmartECommerceAPI.Repositories.Interfaces;

namespace SmartECommerceAPI.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly Dictionary<int, Product> _products = new();

    public Task<List<Product>> GetAllAsync()
        => Task.FromResult(_products.Values.ToList());

    public Task<Product?> GetByIdAsync(int id)
    {
        _products.TryGetValue(id, out var product);
        return Task.FromResult(product);
    }

    public Task AddAsync(Product product)
    {
        _products[product.Id] = product;
        return Task.CompletedTask;
    }
}
