using System.Linq;
using System.Web.Mvc;
using AuthenticShoes_LTW.Models;
using AuthenticShoes_LTW.Models.ViewModels;

namespace AuthenticShoes_LTW.Areas.Customer.Controllers
{
    public class OrderController : Controller
    {
        private AuthenticShoesEntities _db = new AuthenticShoesEntities();

        private string CurrentUserName => User.Identity.IsAuthenticated ? User.Identity.Name : null;

        public ActionResult Index()
        {
            if (CurrentUserName == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Customer" });
            }

            var customer = _db.Customer.FirstOrDefault(c => c.Username == CurrentUserName);
            if (customer == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Customer" });
            }

            var orders = _db.Order
                .Where(o => o.CustomerID == customer.CustomerID)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderSummaryViewModel
                {
                    OrderId = o.OrderID,
                    OrderCode = "ORD" + o.OrderID,
                    OrderDate = (System.DateTime)o.OrderDate,
                    Status = o.OrderStatus,
                    Total = o.TotalAmount
                })
                .ToList();

            var model = new OrderListViewModel { Orders = orders };
            return View(model);
        }

        public ActionResult Details(int id)
        {
            if (CurrentUserName == null)
            {
                return RedirectToAction("Login", "Account", new { area = "Customer" });
            }

            var customer = _db.Customer.FirstOrDefault(c => c.Username == CurrentUserName);
            if (customer == null) return RedirectToAction("Login", "Account", new { area = "Customer" });

            var order = _db.Order.FirstOrDefault(o => o.OrderID == id && o.CustomerID == customer.CustomerID);
            if (order == null) return HttpNotFound();

            var items = _db.OrderDetail
                .Where(d => d.OrderID == order.OrderID)
                .Select(d => new OrderItemViewModel
                {
                    ProductName = d.Product.ProductName,
                    ImageUrl = d.Product.ImageUrl,
                    Size = "", 
                    Quantity = d.Quantity,
                    LineTotal = d.Quantity * d.UnitPrice
                })
                .ToList();

            var model = new OrderSummaryViewModel
            {
                OrderId = order.OrderID,
                OrderCode = "ORD" + order.OrderID,
                OrderDate = (System.DateTime)order.OrderDate,
                Status = order.OrderStatus,
                Total = order.TotalAmount,
                Items = items
            };

            return View(model);
        }
    }
}
