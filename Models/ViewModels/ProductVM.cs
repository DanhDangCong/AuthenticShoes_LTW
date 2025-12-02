using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using AuthenticShoes_LTW;

namespace AuthenticShoes_LTW.Models.ViewModels
{
    public class ProductVM
    {
        public int ProductID { get; set; }
        public int BrandID { get; set; }
        public string BrandName { get; set; } = string.Empty;

        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;
        public string ProductDescription { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int? StockQuantity { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public HttpPostedFileBase ImageFile { get; set; }

        public IEnumerable<SelectListItem> Brands { get; set; }
        public IEnumerable<SelectListItem> Categories { get; set; }
    }
}
