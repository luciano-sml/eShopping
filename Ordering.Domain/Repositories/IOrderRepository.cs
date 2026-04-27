using Ordering.Domain.OrderAggregate;

namespace Ordering.Domain.Repositories;

//This is just the RepositoryContracts or Interface defined at the Domain Layer
//as requisite for the Order Aggregate

public interface IOrderRepository 
{
    Task<Order> CreateAsync(Order order);
    Task<Order> UpdateAsync(Order order);
    Task<Order> GetByIdAsync(int orderId);
}
