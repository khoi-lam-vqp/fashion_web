using System.Collections.Generic;
using FashionApp.Frontend.Models;

namespace FashionApp.Frontend.Services
{
    public interface ICartService
    {
        List<CartItem> GetCart();
        void AddToCart(CartItem item);
        void RemoveFromCart(int variantId);
        void UpdateQuantity(int variantId, int quantity);
        void ClearCart();
        int GetTotalItems();
        decimal GetTotalAmount();
    }
}
