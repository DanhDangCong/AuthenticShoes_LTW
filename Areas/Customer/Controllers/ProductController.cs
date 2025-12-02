using System.Linq;
using System.Web.Mvc;
using AuthenticShoes_LTW.Models;
using AuthenticShoes_LTW.Models.ViewModels;
using System.Collections.Generic;

namespace AuthenticShoes_LTW.Areas.Customer.Controllers
{
    public class ProductController : Controller
    {
        private AuthenticShoesEntities db = new AuthenticShoesEntities();

        public ActionResult Index(int? brandId, int? categoryId)
        {
            var query = db.Product.AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryID == categoryId.Value);

            if (brandId.HasValue)
                query = query.Where(p => p.BrandID == brandId.Value);

            var brands = db.Brand.ToList();
            var categories = db.Category.ToList();

            var productVMs = query.ToList().Select(p => new ProductVM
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

            ViewBag.Brands = brands;
            ViewBag.Categories = categories;
            ViewBag.Products = productVMs;

            return View();
        }

        // GET: Customer/Product/Details/5
        public ActionResult Details(int id)
        {
            var product = db.Product.Find(id);
            if (product == null)
                return HttpNotFound();

            var brand = db.Brand.FirstOrDefault(b => b.BrandID == product.BrandID); 
            var category = db.Category.FirstOrDefault(c => c.CategoryID == product.CategoryID);

            var vm = new ProductVM
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                ProductDescription = product.ProductDescription,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                BrandID = product.BrandID,
                BrandName = brand?.BrandName ?? "Không rõ",
                CategoryID = product.CategoryID,
                CategoryName = category?.CategoryName ?? "Không rõ"
            };

            return View(vm);
        }

    }
}
