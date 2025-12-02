using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AuthenticShoes_LTW.Models.ViewModels
{
    public class OrderDetailVM
    {
        public Order Order { get; set; }
        public Customer Customer { get; set; }
        public List<OrderDetail> Items { get; set; }
    }
}