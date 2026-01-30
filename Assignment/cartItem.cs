using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Assignment.App_Code
{
    public class cartItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; }
        public decimal TotalPrice => Price * Quantity;
    }
}