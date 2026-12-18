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
    public partial class AddProductToOrderWindow : Window
    {
        private int _orderId;
        private List<ProductItem> _allProducts;

        public AddProductToOrderWindow(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            LoadProducts();
        }

        private void LoadProducts()
        {
            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                _allProducts = db.Products
                    .ToList()
                    .Select(p => new ProductItem
                    {
                        ProductId = p.id_product,
                        ProductName = p.Наименование_товара,
                        ManufactureAndProductName = p.Manufacturers.Производство,
                        CategoryName = p.Categories.Категория
                    })
                    .ToList();
                ProductsListView.ItemsSource = _allProducts;
            }
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = searchTb.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(search))
                ProductsListView.ItemsSource = _allProducts;
            else
                ProductsListView.ItemsSource = _allProducts
                    .Where(p => p.ProductName.ToLower().Contains(search))
                    .ToList();
        }

        private void Select_Click(object sender, RoutedEventArgs e)
        {
            var selected = ProductsListView.SelectedItem as ProductItem;
            if (selected == null)
            {
                MessageBox.Show("Выберите товар.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            SelectSizeWindow ssw = new SelectSizeWindow(selected.ProductId, _orderId);
            ssw.ShowDialog();
            Close();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}