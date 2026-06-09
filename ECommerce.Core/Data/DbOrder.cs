using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Core.Data
{
    public class DbOrder
    {
        public int Id { get; set; }
        public string CustomerId { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Processing";
    }
}
