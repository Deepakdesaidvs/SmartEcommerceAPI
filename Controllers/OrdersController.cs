using Microsoft.AspNetCore.Mvc;
using SmartECommerceAPI.DTOs;
using SmartECommerceAPI.Services.Interfaces;

namespace SmartECommerceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;

    public OrdersController(IOrderService service)
    {
        _service = service;
    }

    // ✅ Create Order
    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderDto dto)
    {
        await _service.CreateOrderAsync(dto);
        return Ok("Order Created Successfully");
    }

    // ✅ Get Sales Report (GroupBy Example)
    [HttpGet("sales-report")]
    public async Task<IActionResult> GetSalesReport()
    {
        var report = await _service.GetSalesReportAsync();
        return Ok(report);
    }
}
