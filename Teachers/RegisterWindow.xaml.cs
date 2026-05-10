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
    public partial class RegisterWindow : Window
    {
        private Database db = new Database();

        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void CreateUser_Click(object sender, RoutedEventArgs e)
        {
            db.AddUser(LoginBox.Text, PasswordBox.Password);
            MessageBox.Show("Пользователь создан");
            this.Close();
        }
    }
}
