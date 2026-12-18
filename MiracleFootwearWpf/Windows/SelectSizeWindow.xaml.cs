using MiracleFootwearWpf.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MiracleFootwearWpf.Windows
{
    public partial class SelectSizeWindow : Window
    {
        private int ProductId;
        private int OrderId;
        private List<StockItem> sizes;

        public SelectSizeWindow(int productId, int orderId)
        {
            InitializeComponent();
            ProductId = productId;
            OrderId = orderId;
            LoadSizes();
        }

        private void LoadSizes()
        {
            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                sizes = db.Stock_Items
                    .Where(s => s.id_product == ProductId && s.Количество_доступное_для_заказа > 0)
                    .Select(s => new StockItem
                    {
                        StockItemId = s.id_stock_item,
                        SizeValue = s.Sizes.Размер,
                        Count = s.Количество_доступное_для_заказа
                    })
                    .ToList();
                SizeCb.ItemsSource = sizes;
                SizeCb.DisplayMemberPath = "Display";
                SizeCb.SelectedIndex = 0;
            }
        }

        private void CountTb_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c))
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var selectedSize = SizeCb.SelectedItem as StockItem;
            if (selectedSize == null)
            {
                MessageBox.Show("Выберите размер", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(countTb.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (count > selectedSize.Count)
            {
                MessageBox.Show($"Доступно только {selectedSize.Count} пар", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                decimal price = db.Products.FirstOrDefault(p => p.id_product == ProductId).Цена;
                db.Order_Items.Add(new Order_Items
                {
                    id_order = OrderId,
                    id_stock_item = selectedSize.StockItemId,
                    Количество = count,
                    Цена_за_единицу = (int)price
                });
                var stock = db.Stock_Items.FirstOrDefault(s => s.id_stock_item == selectedSize.StockItemId);
                if (stock != null)
                    stock.Количество_доступное_для_заказа -= count;
                db.SaveChanges();

                var order = db.Orders.FirstOrDefault(o => o.id_order == OrderId);
                var items = db.Order_Items.Where(oi => oi.id_order == OrderId).ToList();
                order.Итоговая_сумма = (int)items.Sum(oi => oi.Количество * oi.Цена_за_единицу);
                db.SaveChanges();
            }
            MessageBox.Show("Товар добавлен в заказ", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}