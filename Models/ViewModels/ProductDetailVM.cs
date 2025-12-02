using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PagedList;
using AuthenticShoes_LTW;

namespace AuthenticShoes_LTW.Models.ViewModels
{
    public class ProductDetailVM
    {
        public Product Product { get; set; }
        public int Quantity { get; set; } = 1;
        public decimal EstimatedValue
        {
            get
            {
                return Product != null ? Product.Price * Quantity : 0;
            }
        }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 3;

        public List<Product> RelatedProducts { get; set; } = new List<Product>();
        public IPagedList<Product> TopProducts { get; set; }
    }
}
