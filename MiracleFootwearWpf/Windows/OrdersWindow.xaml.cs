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
    public partial class OrdersWindow : Window
    {
        private string userRole;

        public OrdersWindow(string userRole)
        {
            InitializeComponent();
            this.userRole = userRole;
            if (userRole != "Администратор")
                deleteOrderBtn.Visibility = Visibility.Collapsed;
            LoadOrders();
        }

        private void LoadOrders()
        {
            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                var orders = db.Orders
                    .Select(o => new OrderItem
                    {
                        OrderId = o.id_order,
                        OrderDate = o.Дата_заказа,
                        ClientFio = o.Users.Фамилия + " " + o.Users.Имя + " " + o.Users.Отчетсво,
                        TotalSum = o.Итоговая_сумма
                    })
                    .ToList();
                OrdersListView.ItemsSource = orders;
            }
        }

        private void ViewOrder_Click(object sender, RoutedEventArgs e)
        {
            var selected = OrdersListView.SelectedItem as OrderItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите заказ для просмотра", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            OrderDetailsWindow odw = new OrderDetailsWindow(selected.OrderId, userRole);
            odw.ShowDialog();
            LoadOrders();
        }

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (userRole != "Администратор")
            {
                MessageBox.Show("Удаление заказов доступно только админу", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var selected = OrdersListView.SelectedItem as OrderItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите заказ для удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var result = MessageBox.Show("Удалить заказ и все его позиции?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes)
                return;

            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                var order = db.Orders.FirstOrDefault(o => o.id_order == selected.OrderId);
                if (order != null)
                {
                    var items = db.Order_Items.Where(oi => oi.id_order == selected.OrderId).ToList();
                    foreach (var item in items)
                    {
                        var stock = db.Stock_Items.FirstOrDefault(s => s.id_stock_item == item.id_stock_item);
                        if (stock != null)
                            stock.Количество_доступное_для_заказа += item.Количество;
                        db.Order_Items.Remove(item);
                    }
                    db.Orders.Remove(order);
                    db.SaveChanges();
                }
            }
            LoadOrders();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}