using System;
using InventoryService.Domain.ValueObjects;
using MediatR;

namespace InventoryService.Application.Commands;

public record CreateProductCommand(string Name, int Stock) : IRequest<Guid>;