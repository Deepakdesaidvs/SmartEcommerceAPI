using Microsoft.AspNetCore.Mvc;
using SmartECommerceAPI.DTOs;
using SmartECommerceAPI.Services.Interfaces;

namespace SmartECommerceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get(int page = 1, int pageSize = 5)
        => Ok(await _service.GetAllAsync(page, pageSize));

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        await _service.AddAsync(dto);
        return Ok("Product Added");
    }
}
