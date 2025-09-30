using MediatR;
using InventoryService.Application.DTOs;
using System;

namespace InventoryService.Application.Queries;

public record GetProductQuery(Guid Id) : IRequest<ProductDto>;