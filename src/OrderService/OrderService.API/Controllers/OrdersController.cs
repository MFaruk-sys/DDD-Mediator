using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OrderService.Application.Commands;
using OrderService.Application.Queries;
using OrderService.Application.DTOs;
using System.Threading.Tasks;
using System;

namespace OrderService.API.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IMediator mediator, ILogger<OrdersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command)
    {
        _logger.LogInformation("Received request to create order for customer: {CustomerName}", command.CustomerName);
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(Get), new { id }, new { Id = id });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        _logger.LogInformation("Received request to get order with ID: {OrderId}", id);
        var query = new GetOrderQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}