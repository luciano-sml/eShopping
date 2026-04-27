using Ordering.Domain.OrderAggregate;
using Ordering.Domain;
using Ordering.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Ordering.Domain.Repositories;


namespace Ordering.Infrastructure.Repositories
{
   
        public class OrderRepository : IOrderRepository
    {
            private OrderContext _orderContext;
            public OrderRepository(OrderContext context)
            {
            _orderContext = context;
            }

            public async Task<Order> CreateAsync(Order order)
            {
            _orderContext.Add(order);
                await _orderContext.SaveChangesAsync();
                return order;
            }

            public async Task<Order> GetByIdAsync(int id)
            {
                return await _orderContext.Orders.FindAsync(id);
            }

            public async Task<IEnumerable<Order>> GetAllOrders()
            {
                try
                {
                    var orders = await _orderContext.Orders.ToListAsync();
                    return orders       ;
                }
                catch (Exception)
                {
                    throw;
                }

            }

            public async Task<Order> RemoveAsync(Order order)
            {
            _orderContext.Remove(order);
                await _orderContext.SaveChangesAsync();
                return order;
            }

            public async Task<Order> UpdateAsync(Order order)
            {
            _orderContext.Update(order);
                await _orderContext.SaveChangesAsync();
                return order;
            }


        }
    }
