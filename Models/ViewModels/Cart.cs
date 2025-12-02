using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AuthenticShoes_LTW.Models.ViewModels
{
    [Serializable]
    public class Cart
    {
        private List<CartItem> items = new List<CartItem>();

        public IEnumerable<CartItem> Items => items;

        public void AddItem(int productId, string productImage, string productName,
                            decimal unitPrice, int quantity, string category)
        {
            var existingItem = items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem == null)
            {
                items.Add(new CartItem
                {
                    ProductId = productId,
                    ProductImage = productImage,
                    ProductName = productName,
                    UnitPrice = unitPrice,
                    Quantity = quantity
                });
            }
            else
            {
                existingItem.Quantity += quantity;
            }
        }

        public void RemoveItem(int productId)
        {
            items.RemoveAll(i => i.ProductId == productId);
        }

        public decimal TotalValue()
        {
            return Items.Sum(x => x.TotalPrice);
        }

        public void Clear()
        {
            items.Clear();
        }

        public void UpdateQuantity(int productId, int quantity)
        {
            var item = items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                item.Quantity = quantity;
            }
        }
    }
}