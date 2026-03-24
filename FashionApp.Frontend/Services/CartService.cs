using System.Collections.Generic;
using System.Linq;
using FashionApp.Frontend.Models;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace FashionApp.Frontend.Services
{
    public class CartService : ICartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CartSessionKey = "FashionApp_Cart";

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession? Session => _httpContextAccessor.HttpContext?.Session;

        public List<CartItem> GetCart()
        {
            var cartJson = Session?.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }
            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        public void AddToCart(CartItem item)
        {
            var cart = GetCart();
            var existingItem = cart.FirstOrDefault(i => i.VariantId == item.VariantId);

            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                cart.Add(item);
            }

            SaveCart(cart);
        }

        public void RemoveFromCart(int variantId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.VariantId == variantId);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }
        }

        public void UpdateQuantity(int variantId, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.VariantId == variantId);
            if (item != null)
            {
                item.Quantity = quantity;
                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                }
                SaveCart(cart);
            }
        }

        public void ClearCart()
        {
            Session?.Remove(CartSessionKey);
        }

        public int GetTotalItems()
        {
            return GetCart().Sum(i => i.Quantity);
        }

        public decimal GetTotalAmount()
        {
            return GetCart().Sum(i => i.Total);
        }

        private void SaveCart(List<CartItem> cart)
        {
            Session?.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
        }
    }
}
