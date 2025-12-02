using AuthenticShoes_LTW.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace AuthenticShoes_LTW.Areas.Admin.Controllers
{
    public class ReviewController : Controller
    {
        private AuthenticShoesEntities db = new AuthenticShoesEntities();

        // GET: Admin/Review
        public ActionResult Index()
        {
            var reviews = db.ProductReview
                            .Include(r => r.Customer)
                            .Include(r => r.Product)
                            .OrderByDescending(r => r.CreatedAt)
                            .ToList();
            return View(reviews);
        }

        // GET: Admin/Review/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var review = db.ProductReview
                           .Include(r => r.Customer)
                           .Include(r => r.Product)
                           .FirstOrDefault(r => r.ReviewID == id);

            if (review == null)
                return HttpNotFound();

            return View(review);
        }

        // GET: Admin/Review/Create
        public ActionResult Create()
        {
            ViewBag.Customers = db.Customer.ToList();
            ViewBag.Products = db.Product.ToList();
            return View();
        }

        // POST: Admin/Review/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProductReview review)
        {
            if (ModelState.IsValid)
            {
                review.CreatedAt = DateTime.Now;
                db.ProductReview.Add(review);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Customers = db.Customer.ToList();
            ViewBag.Products = db.Product.ToList();
            return View(review);
        }

        // GET: Admin/Review/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var review = db.ProductReview.Find(id);
            if (review == null)
                return HttpNotFound();

            ViewBag.Customers = db.Customer.ToList();
            ViewBag.Products = db.Product.ToList();
            return View(review);
        }

        // POST: Admin/Review/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProductReview review)
        {
            if (ModelState.IsValid)
            {
                db.Entry(review).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Customers = db.Customer.ToList();
            ViewBag.Products = db.Product.ToList();
            return View(review);
        }

        // GET: Admin/Review/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var review = db.ProductReview
                           .Include(r => r.Customer)
                           .Include(r => r.Product)
                           .FirstOrDefault(r => r.ReviewID == id);

            if (review == null)
                return HttpNotFound();

            return View(review);
        }

        // POST: Admin/Review/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var review = db.ProductReview.Find(id);
            db.ProductReview.Remove(review);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
