using AuthenticShoes_LTW.Models;
using AuthenticShoes_LTW.Models.ViewModels;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace AuthenticShoes_LTW.Areas.Admin.Controllers
{
    public class OrderController : Controller
    {
        private AuthenticShoesEntities db = new AuthenticShoesEntities();

        // GET: Admin/Order
        public ActionResult Index(string searchString, string statusFilter, int page = 1, int pageSize = 10)
        {
            var orders = db.Order.Include("Customer").AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
                orders = orders.Where(o => o.Customer.FullName.Contains(searchString));

            if (!string.IsNullOrEmpty(statusFilter))
                orders = orders.Where(o => o.OrderStatus == statusFilter);

            orders = orders.OrderByDescending(o => o.OrderDate);

            ViewBag.SearchString = searchString;
            ViewBag.StatusFilter = statusFilter;
            ViewBag.StatusList = new SelectList(new[] { "Đang xử lý", "Đã giao", "Đã hủy" }, statusFilter);

            return View(orders.ToPagedList(page, pageSize));
        }

        // GET: Admin/Order/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var order = db.Order.Include("Customer").FirstOrDefault(o => o.OrderID == id);
            if (order == null)
                return HttpNotFound();

            return View(order);
        }

        // GET: Admin/Order/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var order = db.Order.Find(id);
            if (order == null)
                return HttpNotFound();

            ViewBag.StatusList = new SelectList(new[] { "Đang xử lý", "Đã giao", "Đã hủy" }, order.OrderStatus);
            return View(order);
        }

        // POST: Admin/Order/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "OrderID,OrderStatus")] Order order)
        {
            if (ModelState.IsValid)
            {
                var dbOrder = db.Order.Find(order.OrderID);
                if (dbOrder != null)
                {
                    dbOrder.OrderStatus = order.OrderStatus;
                    db.SaveChanges();
                }
                return RedirectToAction("Index");
            }

            ViewBag.StatusList = new SelectList(new[] { "Đang xử lý", "Đã giao", "Đã hủy" }, order.OrderStatus);
            return View(order);
        }

        // GET: Admin/Order/OrdersByCustomer/5
        public ActionResult OrdersByCustomer(int customerId)
        {
            var orders = db.Order
                           .Include("Coupon")
                           .Where(o => o.CustomerID == customerId)
                           .OrderByDescending(o => o.OrderDate)
                           .ToList();

            return PartialView("_OrderList", orders);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
