using FluentValidation;
using SmartECommerceAPI.Middleware;
using SmartECommerceAPI.Repositories;
using SmartECommerceAPI.Repositories.Interfaces;
using SmartECommerceAPI.Services;
using SmartECommerceAPI.Services.Interfaces;
using SmartECommerceAPI.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();
builder.Services.AddSingleton<IProductRepository, ProductRepository>();
builder.Services.AddSingleton<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<RequestLoggingMiddleware>();
app.MapControllers();

app.Run();
