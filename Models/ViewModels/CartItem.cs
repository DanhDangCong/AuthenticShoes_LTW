using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;

namespace AuthenticShoes_LTW.Models.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public string DefaultSize { get; set; }

    }

    public class CartItem
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int ProductId { get; set; }

        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }
        public string Size { get; set; } = string.Empty;

        public virtual Product Product { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

}