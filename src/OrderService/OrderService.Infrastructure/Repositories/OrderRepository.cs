using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;
using OrderService.Infrastructure.Persistence;

namespace OrderService.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _context;
    private readonly ILogger<OrderRepository> _logger;

    public OrderRepository(OrderDbContext context, ILogger<OrderRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Order> GetByIdAsync(Guid id)
    {
        _logger.LogInformation("Retrieving order with ID: {OrderId}", id);
        return await _context.Orders.FindAsync(id);
    }

    public async Task AddAsync(Order order)
    {
        _logger.LogInformation("Adding order with ID: {OrderId}", order.Id);
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
    }
}