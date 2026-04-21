using Basket.Domain.Entities;
using Basket.Domain.Repositories;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace Basket.Infrastructure.Repositories;

public class BasketRepository : IBasketRepository
{
    private readonly IDistributedCache _redisCache;

    public BasketRepository(IDistributedCache redisCache)
    {
        _redisCache = redisCache;
    }
    public async Task<Cart> GetBasketAsync(string userID)
    {
        var basket = await _redisCache.GetStringAsync(userID);
        if (string.IsNullOrEmpty(basket))
        {
            return null;
        }

        return JsonConvert.DeserializeObject<Cart>(basket);
    }

    public async Task<Cart> UpdateBasketAsync(Cart shoppingCart)
    {
        await _redisCache.SetStringAsync(shoppingCart.BuyerId, JsonConvert.SerializeObject(shoppingCart));
        return await GetBasketAsync(shoppingCart.BuyerId);
    }

    public async Task DeleteBasketAsync(string userId)
    {
        await _redisCache.RemoveAsync(userId);
    }
}