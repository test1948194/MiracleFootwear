using System;

namespace MiracleFootwearWpf.Models
{
    public class OrderItem
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string ClientFio { get; set; }
        public decimal TotalSum { get; set; }
    }
}