using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiracleFootwearWpf.Models
{
    public class ProductItemInfo
    {
        public int ProductId { get; set; }
        public string ImagePath { get; set; }
        public string Manufacture { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductStock { get; set; }
        public string ProductDescription { get; set; }
        public string ProductSize { get; set; }
        public int ProductCount { get; set; }
    }
}