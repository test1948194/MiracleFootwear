namespace MiracleFootwearWpf.Models
{
    public class OrderItemDetail
    {
        public int OrderItemId { get; set; }
        public int StockItemId { get; set; }
        public string ProductName { get; set; }
        public string Manufacture { get; set; }
        public double SizeValue { get; set; }
        public string Size => SizeValue.ToString();
        public int Quantity { get; set; }
        public int UnitPrice { get; set; }
        public int Total => Quantity * UnitPrice;
    }
}