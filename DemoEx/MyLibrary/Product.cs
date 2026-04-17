using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLibrary
{
    public class Product
    {
        public string Article { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal Price { get; set; }
        public string Supplier { get; set; }
        public string Manufacturer { get; set; }
        public string Category { get; set; }
        public int CurrentDiscount { get; set; }
        public int StockQuantity { get; set; }
        public string Description { get; set; }
        public string Photo { get; set; }   // только имя файла

        public decimal FinalPrice => Price * (100 - CurrentDiscount) / 100;
        public bool HasDiscount => CurrentDiscount > 0;
        public bool OutOfStock => StockQuantity <= 0;
        public bool DiscountMoreThan15 => CurrentDiscount > 15;
    }
}
