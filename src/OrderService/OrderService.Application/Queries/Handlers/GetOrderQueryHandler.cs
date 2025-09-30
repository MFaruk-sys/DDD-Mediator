using MediatR;
using Microsoft.Extensions.Logging;
using OrderService.Domain.Repositories;
using OrderService.Application.DTOs;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;

namespace OrderService.Application.Queries;

public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, OrderDto>
{
    private readonly IOrderRepository _repository;
    private readonly ILogger<GetOrderQueryHandler> _logger;

    public GetOrderQueryHandler(IOrderRepository repository, ILogger<GetOrderQueryHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<OrderDto> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching order with ID: {OrderId}", request.Id);
        var order = await _repository.GetByIdAsync(request.Id);
        if (order == null)
        {
            _logger.LogWarning("Order with ID {OrderId} not found.", request.Id);
            throw new KeyNotFoundException($"Order with ID {request.Id} not found.");
        }
        return new OrderDto { Id = order.Id, CustomerName = order.CustomerName, TotalAmount = order.TotalAmount.Amount };
    }
}