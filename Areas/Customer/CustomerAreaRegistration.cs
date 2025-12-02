using System.Web.Mvc;

namespace AuthenticShoes_LTW.Areas.Customer
{
    public class CustomerAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Customer";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Customer_AddToCart",
                "Customer/Cart/AddToCart/{productId}",
                new { controller = "Cart", action = "AddToCart" },
                namespaces: new[] { "AuthenticShoes_LTW.Areas.Customer.Controllers" }
            );

            context.MapRoute(
                "Customer_default",
                "Customer/{controller}/{action}/{id}",
                new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { "AuthenticShoes_LTW.Areas.Customer.Controllers" }
            );
        }

    }
}