using AuthenticShoes_LTW.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AuthenticShoes_LTW.Areas.Admin.Controllers
{
    public class StatisticsController : Controller
    {
        private AuthenticShoesEntities db = new AuthenticShoesEntities();

        // GET: Admin/Statistics
        public ActionResult Index()
        {
            var productReviewCounts = db.ProductReview
                                        .GroupBy(r => r.Product.ProductName)
                                        .Select(g => new
                                        {
                                            ProductName = g.Key,
                                            ReviewCount = g.Count(),
                                            AvgRating = g.Average(r => r.Rating ?? 0)
                                        })
                                        .ToList();

            ViewBag.ProductNames = productReviewCounts.Select(p => p.ProductName).ToArray();
            ViewBag.ReviewCounts = productReviewCounts.Select(p => p.ReviewCount).ToArray();
            ViewBag.AvgRatings = productReviewCounts.Select(p => Math.Round(p.AvgRating, 2)).ToArray();

            return View(productReviewCounts);
        }
    }
}