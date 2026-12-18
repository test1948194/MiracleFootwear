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
    public partial class ProductInfoWindow : Window
    {
        private int productId;
        private string fio;
        private decimal price;
        private List<StockItem> sizes;
        private List<CartItem> cart;

        public ProductInfoWindow(int productId, string fio, List<CartItem> cart)
        {
            InitializeComponent();
            this.productId = productId;
            this.fio = fio;
            this.cart = cart;
            LoadProduct();
        }

        private void LoadProduct()
        {
            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                var product = db.Products
                    .Where(p => p.id_product == productId)
                    .Select(p => new ProductItemInfo
                    {
                        ProductId = p.id_product,
                        ImagePath = p.Изображение,
                        Manufacture = p.Manufacturers.Производство,
                        ProductName = p.Наименование_товара,
                        CategoryName = p.Categories.Категория,
                        ProductPrice = p.Цена,
                        ProductStock = p.Состав,
                        ProductDescription = p.Описание
                    })
                    .FirstOrDefault();

                if (product == null)
                {
                    MessageBox.Show("Товар не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                    return;
                }

                DateTime now = DateTime.Now;
                DateTime firstDayCurrentMonth = new DateTime(now.Year, now.Month, 1);
                DateTime firstDayPrevMonth = firstDayCurrentMonth.AddMonths(-1);
                bool hasOrdersPrevMonth = db.Order_Items
                    .Any(oi => oi.Stock_Items.id_product == productId &&
                               oi.Orders.Дата_заказа >= firstDayPrevMonth &&
                               oi.Orders.Дата_заказа < firstDayCurrentMonth);
                price = hasOrdersPrevMonth ? product.ProductPrice : product.ProductPrice * 0.75m;

                manufactureTb.Text = product.Manufacture;
                productNameTb.Text = product.ProductName;
                categoryTb.Text = product.CategoryName;
                priceTb.Text = price.ToString("N2") + " руб.";
                stockTb.Text = product.ProductStock;
                descriptionTb.Text = product.ProductDescription;
                productImage.Source = GetImageSource(product.ImagePath);

                sizes = db.Stock_Items
                    .Where(s => s.id_product == productId && s.Количество_доступное_для_заказа > 0)
                    .Select(s => new StockItem
                    {
                        StockItemId = s.id_stock_item,
                        SizeValue = s.Sizes.Размер,
                        Count = s.Количество_доступное_для_заказа
                    })
                    .ToList();

                ProductSizeCb.ItemsSource = sizes;
                ProductSizeCb.DisplayMemberPath = "Display";
                ProductSizeCb.SelectedIndex = 0;
            }
        }

        private ImageSource GetImageSource(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return new BitmapImage(new Uri("pack://application:,,,/Images/picture.png", UriKind.Absolute));
            string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", fileName);
            if (!System.IO.File.Exists(fullPath))
                return new BitmapImage(new Uri("pack://application:,,,/Images/picture.png", UriKind.Absolute));
            return new BitmapImage(new Uri(fullPath, UriKind.Absolute));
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

        private void AddProductToCart_Click(object sender, RoutedEventArgs e)
        {
            var selectedSize = ProductSizeCb.SelectedItem as StockItem;
            if (selectedSize == null)
            {
                MessageBox.Show("Выберите размер товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(countTb.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (count > selectedSize.Count)
            {
                MessageBox.Show($"Доступно только {selectedSize.Count} пар размера {selectedSize.Size}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            cart.Add(new CartItem
            {
                StockItemId = selectedSize.StockItemId,
                ProductId = productId,
                ProductName = productNameTb.Text,
                Manufacture = manufactureTb.Text,
                Size = selectedSize.Size,
                Quantity = count,
                UnitPrice = price
            });

            MessageBox.Show("Товар добавлен в корзину", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void BackToProducts_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}