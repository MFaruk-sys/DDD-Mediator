using System;

namespace InventoryService.Application.DTOs;

public class ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int Stock { get; set; }
}