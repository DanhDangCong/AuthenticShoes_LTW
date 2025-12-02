using AuthenticShoes_LTW.Models;
using PagedList;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace AuthenticShoes_LTW.Areas.Admin.Controllers
{
    public class BrandController : Controller
    {
        private AuthenticShoesEntities db = new AuthenticShoesEntities();

        // Index
        public ActionResult Index(string searchString, int page = 1, int pageSize = 10)
        {
            var brands = db.Brand.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                brands = brands.Where(b => b.BrandName.Contains(searchString));

            brands = brands.OrderBy(b => b.BrandID);

            return View(brands.ToPagedList(page, pageSize));
        }

        // GET: Create/Edit
        public ActionResult CreateOrEdit(int? id)
        {
            Brand brand = id == null ? new Brand() : db.Brand.Find(id);
            if (id != null && brand == null) return HttpNotFound();
            return View("PVBrandCreateEdit", brand);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateOrEdit(Brand brand)
        {
            if (!ModelState.IsValid) return View("PVBrandCreateEdit", brand); 
            if (brand.BrandID == 0)
                db.Brand.Add(brand);
            else
                db.Entry(brand).State = EntityState.Modified;

            db.SaveChanges();
            return RedirectToAction("Index");
        }


        // Delete
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var brand = db.Brand.Find(id);
            if (brand == null) return HttpNotFound();

            return View(brand);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var brand = db.Brand.Find(id);
            if (brand != null)
            {
                db.Brand.Remove(brand);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
