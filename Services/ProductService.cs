using SmartECommerceAPI.DTOs;
using SmartECommerceAPI.Models;
using SmartECommerceAPI.Repositories.Interfaces;
using SmartECommerceAPI.Services.Interfaces;

namespace SmartECommerceAPI.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<ProductDto>> GetAllAsync(int page, int pageSize)
    {
        var products = await _repo.GetAllAsync();

        return products
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                FinalPrice = p.Discount.HasValue
                    ? p.Price - p.Discount.Value
                    : p.Price
            }).ToList();
    }

    public async Task AddAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Id = new Random().Next(1, 10000),
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock,
            Discount = dto.Discount
        };

        await _repo.AddAsync(product);
    }
}
