using MediatR;
using Microsoft.Extensions.Logging;
using InventoryService.Domain.Repositories;
using InventoryService.Application.DTOs;
using System.Threading.Tasks;
using System.Threading;
using System.Collections.Generic;

namespace InventoryService.Application.Queries;

public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDto>
{
    private readonly IProductRepository _repository;
    private readonly ILogger<GetProductQueryHandler> _logger;

    public GetProductQueryHandler(IProductRepository repository, ILogger<GetProductQueryHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ProductDto> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Fetching product with ID: {ProductId}", request.Id);
        var product = await _repository.GetByIdAsync(request.Id);
        if (product == null)
        {
            _logger.LogWarning("Product with ID {ProductId} not found.", request.Id);
            throw new KeyNotFoundException($"Product with ID {request.Id} not found.");
        }
        return new ProductDto { Id = product.Id, Name = product.Name, Stock = product.Stock.Value };
    }
}