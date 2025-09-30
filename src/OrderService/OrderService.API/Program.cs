using Microsoft.EntityFrameworkCore;
using OrderService.Application.Commands;
using OrderService.Domain.Repositories;
using OrderService.Infrastructure.Persistence;
using OrderService.Infrastructure.Repositories;
using SharedKernel.Extensions;
using SharedKernel.Middleware;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Infrastructure.Services;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5001");

// Add services
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddScoped<OrderNotificationService>();
builder.Services.AddCustomLogging();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommand).Assembly));
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseInMemoryDatabase("OrderDb"));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

var app = builder.Build();

// Configure middleware
app.UseCustomExceptionHandler();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
