namespace MiracleFootwearWpf.Models
{
    public class StockItem
    {
        public int StockItemId { get; set; }
        public double SizeValue { get; set; }
        public string Size => SizeValue.ToString();
        public int Count { get; set; }
        public string Display => $"{Size} (доступно: {Count})";
    }
}