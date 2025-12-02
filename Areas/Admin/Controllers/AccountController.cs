using AuthenticShoes_LTW.Models;
using PagedList;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;

using CustomerModel = AuthenticShoes_LTW.Models.Customer;

namespace AuthenticShoes_LTW.Areas.Admin.Controllers
{
    public class AccountController : Controller
    {
        private AuthenticShoesEntities db = new AuthenticShoesEntities();

        public ActionResult Index(string searchString, int page = 1, int pageSize = 10)
        {
            var customers = db.Customer.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                customers = customers.Where(c => c.FullName.Contains(searchString)
                                              || c.Username.Contains(searchString));
            }

            customers = customers.OrderBy(c => c.CustomerID);

            return View(customers.ToPagedList(page, pageSize));
        }
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var customer = db.Customer.Find(id);
            if (customer == null) return HttpNotFound();

            return View(customer);
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "FullName,PhoneNumber,Email,DefaultAddress,Username")] CustomerModel customer)
        {
            if (ModelState.IsValid)
            {
                var user = new User
                {
                    Username = customer.Username,
                    PasswordHash = HashPassword("123456"),
                    UserRole = "C"
                };

                db.User.Add(user);
                db.SaveChanges();

                customer.User = user;
                db.Customer.Add(customer);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(customer);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var customer = db.Customer.Find(id);
            if (customer == null) return HttpNotFound();

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CustomerID,FullName,PhoneNumber,Email,DefaultAddress,Username")] CustomerModel customer)
        {
            if (ModelState.IsValid)
            {
                db.Entry(customer).State = EntityState.Modified;

                // Cập nhật User nếu cần
                var user = db.User.Find(customer.Username);
                if (user != null)
                {
                    user.Username = customer.Username;
                }

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(customer);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var customer = db.Customer.Find(id);
            if (customer == null) return HttpNotFound();

            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var customer = db.Customer
                             .Include(c => c.User)
                             .FirstOrDefault(c => c.CustomerID == id);

            if (customer != null)
            {
                db.Customer.Remove(customer);

                if (customer.User != null)
                {
                    db.User.Remove(customer.User);
                }

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        private string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
