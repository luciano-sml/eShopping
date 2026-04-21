using Basket.Application.Responses;
using Basket.Domain.Entities;
using MediatR;

namespace Basket.Application.Commands;

public class CreateShoppingCartCommand : IRequest<ShoppingCartResponse>
{
    public CreateShoppingCartCommand(string userID, List<CartItem> items)
    {
        UserID = userID;
        Items = items;
    }
    public string UserID { get; set; }
    public List<CartItem> Items { get; set; }
}