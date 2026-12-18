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
    public partial class OrderDetailsWindow : Window
    {
        private int orderId;
        private string userRole;

        public OrderDetailsWindow(int orderId, string userRole)
        {
            InitializeComponent();
            this.orderId = orderId;
            this.userRole = userRole;
            if (userRole != "Администратор")
            {
                orderDateDp.IsEnabled = false;
                deleteItemBtn.Visibility = Visibility.Collapsed;
                saveChangesBtn.Visibility = Visibility.Collapsed;
            }
            LoadOrder();
        }

        private void LoadOrder()
        {
            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                var order = db.Orders.FirstOrDefault(o => o.id_order == orderId);
                if (order == null)
                {
                    MessageBox.Show("Заказ не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }
                orderDateDp.SelectedDate = order.Дата_заказа;
                orderSumTb.Text = order.Итоговая_сумма.ToString("N2") + " руб.";
                clientTb.Text = order.Users.Фамилия + " " + order.Users.Имя + " " + order.Users.Отчетсво;

                var items = db.Order_Items
                    .Where(oi => oi.id_order == orderId)
                    .Select(oi => new OrderItemDetail
                    {
                        OrderItemId = oi.id_order_item,
                        StockItemId = oi.id_stock_item,
                        ProductName = oi.Stock_Items.Products.Наименование_товара,
                        Manufacture = oi.Stock_Items.Products.Manufacturers.Производство,
                        SizeValue = oi.Stock_Items.Sizes.Размер,
                        Quantity = oi.Количество,
                        UnitPrice = oi.Цена_за_единицу
                    })
                    .ToList();
                OrderItemsListView.ItemsSource = items;
            }
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            if (userRole != "Администратор")
                return;
            if (orderDateDp.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату заказа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                var order = db.Orders.FirstOrDefault(o => o.id_order == orderId);
                if (order == null)
                    return;
                order.Дата_заказа = orderDateDp.SelectedDate.Value;
                var items = db.Order_Items.Where(oi => oi.id_order == orderId).ToList();
                order.Итоговая_сумма = (int)items.Sum(oi => oi.Количество * oi.Цена_за_единицу);
                db.SaveChanges();
            }
            MessageBox.Show("Изменения сохранены", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadOrder();
        }

        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (userRole != "Администратор")
            {
                MessageBox.Show("Удаление позиций доступно только админу", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var selected = OrderItemsListView.SelectedItem as OrderItemDetail;
            if (selected == null)
            {
                MessageBox.Show("Выберите товарную позицию для удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var result = MessageBox.Show("Удалить выбранную позицию из заказа?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes)
                return;

            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                var item = db.Order_Items.FirstOrDefault(oi => oi.id_order_item == selected.OrderItemId);
                if (item != null)
                {
                    var stock = db.Stock_Items.FirstOrDefault(s => s.id_stock_item == item.id_stock_item);
                    if (stock != null)
                        stock.Количество_доступное_для_заказа += item.Количество;
                    db.Order_Items.Remove(item);
                    db.SaveChanges();

                    var order = db.Orders.FirstOrDefault(o => o.id_order == orderId);
                    var remaining = db.Order_Items.Where(oi => oi.id_order == orderId).ToList();
                    order.Итоговая_сумма = (int)remaining.Sum(oi => oi.Количество * oi.Цена_за_единицу);
                    db.SaveChanges();
                }
            }
            LoadOrder();
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            AddProductToOrderWindow apw = new AddProductToOrderWindow(orderId);
            apw.ShowDialog();
            LoadOrder();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}