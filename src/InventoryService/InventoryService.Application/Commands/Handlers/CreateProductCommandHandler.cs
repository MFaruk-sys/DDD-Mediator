using MediatR;
using Microsoft.Extensions.Logging;
using InventoryService.Domain.Entities;
using InventoryService.Domain.Repositories;
using System.Threading.Tasks;
using System;
using System.Threading;
using InventoryService.Domain.ValueObjects;

namespace InventoryService.Application.Commands;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IProductRepository _repository;
    private readonly ILogger<CreateProductCommandHandler> _logger;

    public CreateProductCommandHandler(IProductRepository repository, ILogger<CreateProductCommandHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating product: {ProductName}", request.Name);
        var product = new Product(request.Name, new StockQuantity(request.Stock));
        await _repository.AddAsync(product);
        _logger.LogInformation("Product created with ID: {ProductId}", product.Id);
        return product.Id;
    }
}