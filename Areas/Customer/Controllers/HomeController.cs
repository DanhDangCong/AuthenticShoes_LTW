using AuthenticShoes_LTW.Models;
using AuthenticShoes_LTW.Models.ViewModels;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace AuthenticShoes_LTW.Areas.Customer.Controllers
{
    public class HomeController : Controller
    {
        private AuthenticShoesEntities db = new AuthenticShoesEntities();

        public ActionResult Index()
        {
            var products = db.Product
                             .OrderByDescending(p => p.CreatedAt)
                             .Take(10)
                             .ToList();

            var brands = db.Brand.ToList();

            var categories = db.Category.ToList();

            var productVMs = products.Select(p => new ProductVM
            {
                ProductID = p.ProductID,
                ProductName = p.ProductName,
                ProductDescription = p.ProductDescription,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                ImageUrl = p.ImageUrl,
                BrandID = p.BrandID,
                BrandName = brands.FirstOrDefault(b => b.BrandID == p.BrandID)?.BrandName ?? "Không xác định",
                CategoryID = p.CategoryID,
                CategoryName = categories.FirstOrDefault(c => c.CategoryID == p.CategoryID)?.CategoryName ?? "Không xác định"
            }).ToList();

            ViewBag.Products = productVMs;
            ViewBag.Brands = brands;
            ViewBag.Categories = categories;

            return View();
        }
        public ActionResult AddToCart(int productId, int quantity = 1)
        {
            return AddToCart(productId, quantity);   
        } 
    }
}