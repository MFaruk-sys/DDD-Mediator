using System;
using MediatR;
using OrderService.Application.DTOs;

namespace OrderService.Application.Queries;

public record GetOrderQuery(Guid Id) : IRequest<OrderDto>;