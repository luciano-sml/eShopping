using eShop.Ordering.Domain.AggregatesModel.OrderAggregate;

namespace Ordering.Domain.Repositories;

//This is just the RepositoryContracts or Interface defined at the Domain Layer
//as requisite for the Order Aggregate

public interface IOrderRepository 
{
    Order Add(Order order);

    void Update(Order order);

    Task<Order> GetAsync(int orderId);
}
