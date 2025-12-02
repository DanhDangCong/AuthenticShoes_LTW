using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using AuthenticShoes_LTW.Models;
using AuthenticShoes_LTW.Models.ViewModels;
using DBModels = AuthenticShoes_LTW.Models;
using VM = AuthenticShoes_LTW.Models.ViewModels;
namespace AuthenticShoes_LTW.Areas.Customer.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthenticShoesEntities db = new AuthenticShoesEntities();

        // GET: Customer/Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Customer/Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Message"] = "Có lỗi trong form, kiểm tra lại các trường nhập.";
                return View(model);
            }

            // Kiểm tra username đã tồn tại
            var existingUser = db.User.SingleOrDefault(u => u.Username == model.Username);
            if (existingUser != null)
            {
                ModelState.AddModelError("Username", "Tên đăng nhập này đã tồn tại!");
                return View(model);
            }

            try
            {
                // Tạo User
                var user = new AuthenticShoes_LTW.Models.User
                {
                    Username = model.Username,
                    PasswordHash = model.Password, // TODO: hash khi deploy thật
                    UserRole = "C",
                    CreatedAt = DateTime.Now
                };
                db.User.Add(user);

                // Tạo Customer
                var customer = new AuthenticShoes_LTW.Models.Customer
                {
                    Username = model.Username,
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber,
                    Email = model.Email,
                    DefaultAddress = model.DefaultAddress
                };
                db.Customer.Add(customer);

                db.SaveChanges();

                // Tự động login
                Session["Username"] = user.Username;
                Session["UserRole"] = "Customer";
                FormsAuthentication.SetAuthCookie(user.Username, false);

                return RedirectToAction("ProfileInfo");
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Đăng ký thất bại, vui lòng thử lại.";
                System.Diagnostics.Debug.WriteLine("Register Exception: " + ex.Message);
                return View(model);
            }
        }

        // GET: Customer/Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Customer/Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVM model, string returnUrl)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = db.User.SingleOrDefault(u => u.Username == model.UserName
                                                  && u.PasswordHash == model.Password
                                                  && u.UserRole == "C");
            if (user != null)
            {
                Session["Username"] = user.Username;
                Session["UserRole"] = "Customer";
                var customer = db.Customer.FirstOrDefault(c => c.Username == user.Username);
                if (customer != null)
                {
                    Session["Customer"] = customer;
                }

                FormsAuthentication.SetAuthCookie(user.Username, false);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("ProfileInfo");
            }

            ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
            return View(model);
        }

        // GET: Customer/Account/ProfileInfo
        [Authorize]
        public ActionResult ProfileInfo()
        {
            // ưu tiên lấy username từ Session
            string username = Session["Username"]?.ToString() ?? User.Identity.Name;
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login");

            var customer = db.Customer.FirstOrDefault(c => c.Username == username);
            if (customer == null)
                return RedirectToAction("Login");

            return View(customer);
        }

        // POST: Customer/Account/UpdateContact
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult UpdateContact(AuthenticShoes_LTW.Models.Customer model)
        {
            if (!ModelState.IsValid)
                return RedirectToAction("ProfileInfo");

            string username = User.Identity.Name;
            var customer = db.Customer.FirstOrDefault(c => c.Username == username);
            if (customer != null)
            {
                customer.PhoneNumber = model.PhoneNumber;
                customer.Email = model.Email;
                customer.DefaultAddress = model.DefaultAddress;
                db.SaveChanges();
                TempData["Message"] = "Cập nhật thông tin thành công.";
            }

            return RedirectToAction("ProfileInfo");
        }

        // POST: Customer/Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            string username = User.Identity.Name;
            var user = db.User.FirstOrDefault(u => u.Username == username && u.UserRole == "C");
            if (user != null)
            {
                if (user.PasswordHash != currentPassword)
                {
                    TempData["Message"] = "Mật khẩu hiện tại không đúng.";
                    return RedirectToAction("ProfileInfo");
                }

                if (string.IsNullOrEmpty(newPassword) || newPassword != confirmPassword)
                {
                    TempData["Message"] = "Mật khẩu mới không trùng khớp.";
                    return RedirectToAction("ProfileInfo");
                }

                user.PasswordHash = newPassword;
                db.SaveChanges();
                TempData["Message"] = "Đổi mật khẩu thành công.";
            }

            return RedirectToAction("ProfileInfo");
        }

        // GET: Customer/Account/Logout
        [Authorize]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
