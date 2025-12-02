using AuthenticShoes_LTW.Models;
using AuthenticShoes_LTW.Models.ViewModels;
using PagedList;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace AuthenticShoes_LTW.Areas.Admin.Controllers
{
    public class ProductController : Controller
    {
        private AuthenticShoesEntities db = new AuthenticShoesEntities();

        // GET: Admin/Product
        public ActionResult Index(string searchString, int? categoryFilter, int? page)
        {
            int pageSize = 5;
            int pageNumber = page ?? 1;

            var products = db.Product.Include(p => p.Brand).Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                products = products.Where(p => p.ProductName.Contains(searchString));

            if (categoryFilter.HasValue && categoryFilter.Value > 0)
                products = products.Where(p => p.CategoryID == categoryFilter.Value);

            products = products.OrderBy(p => p.ProductID);

            ViewBag.SearchString = searchString;
            ViewBag.CategoryFilter = categoryFilter;
            ViewBag.Categories = db.Category.OrderBy(c => c.CategoryName).ToList();

            var vm = new ProductSearchVM
            {
                Products = products.ToPagedList(pageNumber, pageSize)
            };

            return View(vm);
        }

        // GET: Admin/Product/Create/Edit
        public ActionResult PVCreateEditProduct(int? id, string searchString, int? categoryFilter, int? page)
        {
            Product product;
            if (id.HasValue)
            {
                product = db.Product.Find(id.Value);
                if (product == null) return HttpNotFound();
            }
            else
            {
                product = new Product { Price = 0, StockQuantity = 0 };
            }

            FillDropDowns(product.BrandID, product.CategoryID);

            ViewBag.SearchString = searchString;
            ViewBag.CategoryFilter = categoryFilter;
            ViewBag.Page = page;

            return View(product);
        }

        // POST: Admin/Product/Create/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PVCreateEditProduct(Product product, string searchString, int? categoryFilter, int? page)
        {
            if (ModelState.IsValid)
            {
                if (product.Price < 0) product.Price = 0;
                if (product.Price > 100000000) product.Price = 100000000;
                if (string.IsNullOrWhiteSpace(product.ImageUrl)) product.ImageUrl = null;

                if (product.ProductID > 0)
                {
                    db.Entry(product).State = EntityState.Modified;
                }
                else
                {
                    db.Product.Add(product);
                }

                db.SaveChanges();
                return RedirectToAction("Index", new { searchString, categoryFilter, page });
            }

            FillDropDowns(product.BrandID, product.CategoryID);
            ViewBag.SearchString = searchString;
            ViewBag.CategoryFilter = categoryFilter;
            ViewBag.Page = page;

            return View(product);
        }

        // GET: Admin/Product/Delete
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var product = db.Product.Find(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = db.Product.Find(id);
            if (product != null)
            {
                db.Product.Remove(product);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        private void FillDropDowns(int? selectedBrand = null, int? selectedCategory = null)
        {
            ViewBag.BrandID = new SelectList(db.Brand.OrderBy(b => b.BrandName), "BrandID", "BrandName", selectedBrand);
            ViewBag.CategoryID = new SelectList(db.Category.OrderBy(c => c.CategoryName), "CategoryID", "CategoryName", selectedCategory);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
