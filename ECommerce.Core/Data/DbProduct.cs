using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Core.Data
{
    public class DbProduct
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockLevel { get; set; }
    }
}
