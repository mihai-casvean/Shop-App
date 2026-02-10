using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shop_App.Models;

namespace Shop_App.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int Quantity { get; set; }
        public int TotalPrice { get; set; }
    }
}
