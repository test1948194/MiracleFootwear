using MiracleFootwearWpf.Models;
using MiracleFootwearWpf.Windows;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MiracleFootwearWpf.Windows
{
    public partial class MainWindow : Window
    {
        private List<ProductItem> allProducts;
        private List<CartItem> cart = new List<CartItem>();
        private string currentFio;
        private string currentRole;

        public MainWindow(string fio, string role)
        {
            InitializeComponent();
            currentFio = fio;
            currentRole = role;
            fioTBlock.Text = fio;
            if (role == "Администратор" || role == "Менеджер")
                ordersBtn.Visibility = Visibility.Visible;
            allProducts = new List<ProductItem>();
            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                LoadProducts(db);
                InitData(db);
            }
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow ow = new OrdersWindow(currentRole);
            ow.ShowDialog();
            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                LoadProducts(db);
            }
            ApplyFilters();
        }

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            OrderProcessWindow opw = new OrderProcessWindow(currentFio, cart);
            opw.ShowDialog();
            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                LoadProducts(db);
            }
            ApplyFilters();
        }

        private void LoadProducts(MiracleFootwearEntities db)
        {
            Brush lowStockBrush = (SolidColorBrush)FindResource("Count");
            Brush normalStockBrush = (SolidColorBrush)FindResource("Accent");
            DateTime now = DateTime.Now;
            DateTime firstDayCurrentMonth = new DateTime(now.Year, now.Month, 1);
            DateTime firstDayPrevMonth = firstDayCurrentMonth.AddMonths(-1);
            var products = db.Products
                .ToList()
                .Select(
                    p => new ProductItem
                    {
                        ProductId = p.id_product,
                        ImagePath = p.Изображение,
                        ManufactureAndProductName = p.Manufacturers.Производство + " | " + p.Наименование_товара,
                        ProductName = p.Наименование_товара,
                        ProductDescription = p.Описание,
                        CategoryName = p.Categories.Категория,
                        QuantityLabel = p.Stock_Items.Sum(s => s.Количество_доступное_для_заказа) > 5
                            ? "много"
                            : "мало",
                        ProductStock = p.Состав,
                        CardBackground = p.Stock_Items.Sum(s => s.Количество_доступное_для_заказа) <= 3
                            ? lowStockBrush
                            : normalStockBrush,
                        BasePrice = p.Цена,
                        BasePriceDecorations = p.Stock_Items.Any(si => si.Order_Items.Any(oi =>
                            oi.Orders.Дата_заказа >= firstDayPrevMonth &&
                            oi.Orders.Дата_заказа < firstDayCurrentMonth))
                                ? null
                                : TextDecorations.Strikethrough,
                        FinalProductPrice = p.Stock_Items.Any(si => si.Order_Items.Any(oi =>
                            oi.Orders.Дата_заказа >= firstDayPrevMonth &&
                            oi.Orders.Дата_заказа < firstDayCurrentMonth))
                                ? p.Цена
                                : p.Цена * 0.75m
                    }
                ).ToList();
            allProducts = products;
            ListProducts.ItemsSource = products;
        }

        private void InitData(MiracleFootwearEntities db)
        {
            var categories = db.Categories.Select(c => c.Категория).ToList();
            categories.Insert(0, "Все категории");
            categoryCb.ItemsSource = categories;
            categoryCb.SelectedIndex = 0;
            sortPriceCb.ItemsSource = new[]
            {
                "По возрастанию",
                "По убыванию"
            };
            sortPriceCb.SelectedIndex = 0;
        }

        private void SearchProduct_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<ProductItem> filteredProducts = allProducts;
            string searchText = searchTb.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filteredProducts = filteredProducts.Where(p =>
                    (p.ProductName ?? "").ToLower().Contains(searchText) ||
                    (p.ProductDescription ?? "").ToLower().Contains(searchText));
            }
            if (categoryCb.SelectedItem != null)
            {
                string selectedCategory = categoryCb.SelectedItem.ToString();
                if (selectedCategory != "Все категории")
                {
                    filteredProducts = filteredProducts.Where(p => p.CategoryName == selectedCategory);
                }
            }
            if (sortPriceCb.SelectedItem != null)
            {
                string selectedSort = sortPriceCb.SelectedItem.ToString();
                if (selectedSort == "По возрастанию")
                {
                    filteredProducts = filteredProducts.OrderBy(p => p.FinalProductPrice);
                }
                else if (selectedSort == "По убыванию")
                {
                    filteredProducts = filteredProducts.OrderByDescending(p => p.FinalProductPrice);
                }
            }
            ListProducts.ItemsSource = filteredProducts.ToList();
        }

        private void SelectProduct_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectionProduct = ListProducts.SelectedItem as ProductItem;
            if (selectionProduct == null)
                return;

            ListProducts.SelectedItem = null;

            ProductInfoWindow pif = new ProductInfoWindow(selectionProduct.ProductId, currentFio, cart);
            pif.ShowDialog();

            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                LoadProducts(db);
            }
            ApplyFilters();
        }
    }
}