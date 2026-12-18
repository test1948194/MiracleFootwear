using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace MiracleFootwearWpf.Models
{
    public class ProductItem
    {
        public int ProductId { get; set; }
        public string ImagePath { get; set; }
        public string ManufactureAndProductName { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public string CategoryName { get; set; }
        public string QuantityLabel { get; set; }
        public string ProductStock { get; set; }
        public Brush CardBackground { get; set; }
        public int BasePrice { get; set; }
        public TextDecorationCollection BasePriceDecorations { get; set; }
        public decimal FinalProductPrice { get; set; }
    }
}
