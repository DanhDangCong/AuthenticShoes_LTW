using AuthenticShoes_LTW.Models;
using PagedList;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace AuthenticShoes_LTW.Areas.Admin.Controllers
{
    public class CouponController : Controller
    {
        private AuthenticShoesEntities db = new AuthenticShoesEntities();

        // GET: Admin/Coupon
        public ActionResult Index(string searchString, int page = 1, int pageSize = 10)
        {
            var coupons = db.Coupon.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                coupons = coupons.Where(c => c.CouponCode.Contains(searchString));
            }

            coupons = coupons.OrderBy(c => c.CouponID);

            return View(coupons.ToPagedList(page, pageSize));
        }

        // GET: Admin/Coupon/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var coupon = db.Coupon.Find(id);
            if (coupon == null) return HttpNotFound();

            return View(coupon);
        }

        // GET: Admin/Coupon/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Coupon/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CouponCode,DiscountPercent,StartDate,EndDate,UsageLimit")] Coupon coupon)
        {
            if (ModelState.IsValid)
            {
                db.Coupon.Add(coupon);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(coupon);
        }

        // GET: Admin/Coupon/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var coupon = db.Coupon.Find(id);
            if (coupon == null) return HttpNotFound();

            return View(coupon);
        }

        // POST: Admin/Coupon/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CouponID,CouponCode,DiscountPercent,StartDate,EndDate,UsageLimit")] Coupon coupon)
        {
            if (ModelState.IsValid)
            {
                db.Entry(coupon).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(coupon);
        }

        // GET: Admin/Coupon/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var coupon = db.Coupon.Find(id);
            if (coupon == null) return HttpNotFound();

            return View(coupon);
        }

        // POST: Admin/Coupon/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var coupon = db.Coupon.Find(id);
            if (coupon != null)
            {
                db.Coupon.Remove(coupon);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
