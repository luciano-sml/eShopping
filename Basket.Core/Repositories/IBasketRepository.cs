using System;
using System.Collections.Generic;
using System.Text;
using Basket.Domain.Entities;

namespace Basket.Domain.Repositories
{
    public interface IBasketRepository
    {
        Task<Cart?> GetBasketAsync(string userId);
        Task<Cart> UpdateBasketAsync(Cart cart);
        Task DeleteBasketAsync(string userId);
    }
}
