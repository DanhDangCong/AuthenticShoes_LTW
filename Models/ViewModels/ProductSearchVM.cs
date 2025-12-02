using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PagedList;
using AuthenticShoes_LTW.Models;

namespace AuthenticShoes_LTW.Models.ViewModels
{
    public class ProductSearchVM
    {
        public string SearchString { get; set; }
        public int? CategoryFilter { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = 8;

        public IPagedList<Product> Products { get; set; }
    }
}