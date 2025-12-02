using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AuthenticShoes_LTW.Models.ViewModels
{
    public class CartItemViewModel
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string Size { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal LineTotal => Quantity * Price;
    }

    public class CartViewModel
    {
        public List<CartItemViewModel> Items { get; set; } = new List<CartItemViewModel>();
        public decimal SubTotal => Items.Sum(x => x.LineTotal);
        public decimal Shipping => 0;
        public decimal Total => SubTotal + Shipping;
    }
}
