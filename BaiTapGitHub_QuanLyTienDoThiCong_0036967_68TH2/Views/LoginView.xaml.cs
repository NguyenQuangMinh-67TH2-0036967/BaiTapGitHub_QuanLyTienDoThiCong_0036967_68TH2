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

namespace Demo
{
    public partial class LoginView : Window
    {
        LoginViewModel viewModel = new LoginViewModel();

        public LoginView()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;

            bool result = viewModel.Login(username, password);

            if (result)
                MessageBox.Show("Login thành công");
            else
                MessageBox.Show("Sai tài khoản hoặc mật khẩu");
        }
    }
}