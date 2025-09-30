using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using InventoryService.Application.Commands;
using InventoryService.Application.Queries;
using InventoryService.Application.DTOs;
using System.Threading.Tasks;
using System;

namespace InventoryService.API.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IMediator mediator, ILogger<ProductsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        _logger.LogInformation("Received request to create product: {ProductName}", command.Name);
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(Get), new { id }, new { Id = id });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        _logger.LogInformation("Received request to get product with ID: {ProductId}", id);
        var query = new GetProductQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}