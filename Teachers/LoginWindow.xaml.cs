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
using Teachers.Data;

namespace Teachers
{
    public partial class LoginWindow : Window
    {
        private Database db = new Database();
        public LoginWindow()
        {
            InitializeComponent();
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (db.CheckUser(LoginBox.Text, PasswordBox.Password))
            {
                MainWindow main = new MainWindow();
                main.IsGuest = false;
                main.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }
        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.IsGuest = true;
            main.Show();
            this.Close();
        }
        private void Register_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow reg = new RegisterWindow();
            reg.ShowDialog();
        }
    }
}