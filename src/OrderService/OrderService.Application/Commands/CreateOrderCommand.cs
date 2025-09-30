using System;
using MediatR;

namespace OrderService.Application.Commands;

public record CreateOrderCommand(string CustomerName, decimal TotalAmount, string Currency) : IRequest<Guid>;