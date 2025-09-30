using Microsoft.EntityFrameworkCore;
using InventoryService.Application.Commands;
using InventoryService.Domain.Repositories;
using InventoryService.Infrastructure.Persistence;
using InventoryService.Infrastructure.Repositories;
using SharedKernel.Extensions;
using SharedKernel.Middleware;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using InventoryService.Infrastructure.Services;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5002");

// Add services
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddScoped<InventoryAlertService>();
builder.Services.AddCustomLogging();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly));
builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseInMemoryDatabase("InventoryDb"));
builder.Services.AddScoped<IProductRepository, ProductRepository>();

var app = builder.Build();

// Configure middleware
app.UseCustomExceptionHandler();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
