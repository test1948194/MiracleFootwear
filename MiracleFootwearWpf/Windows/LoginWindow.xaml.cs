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
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = loginTb.Text.Trim();
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            using (MiracleFootwearEntities db = new MiracleFootwearEntities())
            {
                var user = db.Users.FirstOrDefault(u => u.Логин == login);
                if (user != null)
                {
                    string fio = user.Фамилия + " " + user.Имя + " " + user.Отчетсво;
                    string role = user.Roles != null ? user.Roles.Роль : "Клиент";
                    MainWindow mw = new MainWindow(fio, role);
                    mw.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Пользователь не найден", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}