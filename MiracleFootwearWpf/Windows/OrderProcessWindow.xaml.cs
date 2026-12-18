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
    public partial class OrderProcessWindow : Window
    {
        private string fio;
        private List<CartItem> cart;

        public OrderProcessWindow(string fio, List<CartItem> cart)
        {
            InitializeComponent();
            this.fio = fio;
            this.cart = cart;
            RefreshCart();
        }

        private void RefreshCart()
        {
            CartListView.ItemsSource = null;
            CartListView.ItemsSource = cart;
            totalTb.Text = "Итого: " + cart.Sum(c => c.Total).ToString("N2") + " руб.";
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var selected = CartListView.SelectedItem as CartItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите товарную позицию для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            cart.Remove(selected);
            RefreshCart();
        }

        private void ClearCart_Click(object sender, RoutedEventArgs e)
        {
            if (cart.Count == 0)
                return;
            var result = MessageBox.Show("Очистить корзину?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;
            cart.Clear();
            RefreshCart();
        }

        private void ConfirmOrder_Click(object sender, RoutedEventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста! Добавьте товары", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Подтвердить заказ на сумму {cart.Sum(c => c.Total):N2} руб?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;

            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                var user = db.Users.FirstOrDefault(u => (u.Фамилия + " " + u.Имя + " " + u.Отчетсво) == fio);
                if (user == null)
                {
                    MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Orders order = new Orders
                {
                    Дата_заказа = DateTime.Now,
                    id_user = user.id_user,
                    Итоговая_сумма = (int)cart.Sum(c => c.Total)
                };

                try
                {
                    db.Orders.Add(order);
                    db.SaveChanges();
                }
                catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
                {
                    var inner = ex.InnerException?.InnerException?.Message
                                ?? ex.InnerException?.Message
                                ?? ex.Message;
                    MessageBox.Show(inner, "Ошибка сохранения заказа", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                foreach (var item in cart)
                {
                    db.Order_Items.Add(new Order_Items
                    {
                        id_order = order.id_order,
                        id_stock_item = item.StockItemId,
                        Количество = item.Quantity,
                        Цена_за_единицу = (int)item.UnitPrice
                    });

                    var stock = db.Stock_Items.FirstOrDefault(s => s.id_stock_item == item.StockItemId);
                    if (stock != null)
                        stock.Количество_доступное_для_заказа -= item.Quantity;
                }

                try
                {
                    db.SaveChanges();
                }
                catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
                {
                    var inner = ex.InnerException?.InnerException?.Message
                                ?? ex.InnerException?.Message
                                ?? ex.Message;
                    MessageBox.Show(inner, "Ошибка сохранения позиций", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            MessageBox.Show("Заказ успешно оформлен", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            cart.Clear();
            Close();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}