namespace OrderService.Domain.Interfaces;

public interface IOrderDomainService
{
    bool IsValidOrderAmount(decimal amount);
}