using AuthenticShoes_LTW.Models;
using AuthenticShoes_LTW.Models.ViewModels;
using System;
using System.Linq;
using System.Web.Mvc;

namespace AuthenticShoes_LTW.Areas.Customer.Controllers
{
    public class CartController : Controller
    {
        private readonly AuthenticShoesEntities db = new AuthenticShoesEntities();

        private Cart GetCart()
        {
            var cart = Session["Cart"] as Cart;
            if (cart == null)
            {
                cart = new Cart();
                Session["Cart"] = cart;
            }
            return cart;
        }

        
        public ActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

       
        [HttpPost]
        public ActionResult Remove(int ProductID)
        {
            var cart = GetCart();
            cart.RemoveItem(ProductID);
            return RedirectToAction("Index");
        }

        
        public ActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Items.Any())
            {
                return RedirectToAction("Index");
            }

            var model = new CheckoutVM();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Checkout(CheckoutVM model)
        {
            var cart = GetCart();
            if (!cart.Items.Any())
            {
                ModelState.AddModelError("", "Giỏ hàng đang trống.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var customer = Session["Customer"] as AuthenticShoes_LTW.Models.Customer;
            if (customer == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Customer" });
            }

            decimal total = cart.TotalValue(); // tổng tạm tính
            decimal discountAmount = 0;
            Coupon coupon = null;

            // --- Xử lý coupon ---
            if (!string.IsNullOrWhiteSpace(model.CouponCode))
            {
                coupon = db.Coupon
                           .FirstOrDefault(c => c.CouponCode == model.CouponCode
                                             && c.StartDate <= DateTime.Now
                                             && c.EndDate >= DateTime.Now
                                             && c.UsedCount < c.UsageLimit);

                if (coupon == null)
                {
                    ModelState.AddModelError("CouponCode", "Mã giảm giá không hợp lệ hoặc đã hết hạn.");
                    return View(model);
                }

                discountAmount = total * (coupon.DiscountPercent ?? 0m) / 100m;
                total -= discountAmount;

                // Lưu coupon vào Session để hiển thị ở Checkout View
                Session["Coupon"] = coupon;
            }
            else
            {
                Session["Coupon"] = null;
            }

            // --- Tạo Order ---
            var order = new Order
            {
                CustomerID = customer.CustomerID,
                OrderDate = DateTime.Now,
                ShippingAddress = model.Address,
                Phone = model.Phone,
                Email = model.Email,
                TotalAmount = total,
                PaymentMethod = model.PaymentMethod,
                CouponID = coupon?.CouponID, // nếu có coupon
            };
            db.Order.Add(order);
            db.SaveChanges();

            // --- Thêm chi tiết đơn ---
            foreach (var item in cart.Items)
            {
                var detail = new OrderDetail
                {
                    OrderID = order.OrderID,
                    ProductID = item.ProductId,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity
                };
                db.OrderDetail.Add(detail);
            }
            db.SaveChanges();

            // --- Cập nhật số lần dùng coupon ---
            if (coupon != null)
            {
                coupon.UsedCount += 1;
                db.SaveChanges();
            }

            cart.Clear();
            return RedirectToAction("Success", new { id = order.OrderID });
        }


        public ActionResult Success(int? id)
        {
            if (!id.HasValue)
                return RedirectToAction("Index", "Home", new { area = "Customer" });

            var order = db.Order.Find(id.Value);
            if (order == null) return HttpNotFound();

            var customer = db.Customer.FirstOrDefault(c => c.CustomerID == order.CustomerID);
            ViewBag.CustomerName = customer?.FullName;
            ViewBag.CustomerEmail = customer?.Email;
            ViewBag.CustomerPhone = customer?.PhoneNumber;

            return View(order);
        }
        [HttpGet]
        public ActionResult AddToCart(int productId, int quantity = 1)
        {
            var product = db.Product.Find(productId);
            if (product == null) return HttpNotFound();

            var cart = GetCart();
            cart.AddItem(
                product.ProductID,
                product.ImageUrl,
                product.ProductName,
                product.Price,
                quantity,
                product.CategoryID.ToString()
            );

            return RedirectToAction("Index");
        }
        [Authorize]
        public ActionResult OrderHistory()
        {
            // lấy customer từ Session (đã set sau login/register)
            var customer = Session["Customer"] as AuthenticShoes_LTW.Models.Customer;
            if (customer == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Customer" });
            }

            int customerId = customer.CustomerID;

            var orders = db.Order
                           .Where(o => o.CustomerID == customerId)
                           .OrderByDescending(o => o.OrderDate)
                           .ToList();

            return View(orders); // view OrderHistory.cshtml, @model IEnumerable<Order>
        }


    }
}
