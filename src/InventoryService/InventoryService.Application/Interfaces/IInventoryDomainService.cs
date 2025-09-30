namespace InventoryService.Domain.Interfaces;

public interface IInventoryDomainService
{
    bool IsStockSufficient(int stock, int requested);
}