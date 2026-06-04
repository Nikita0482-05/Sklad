using System.Windows;

namespace WarehouseShop.Client
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                lblError.Text = "Введите логин!";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                lblError.Text = "Введите пароль!";
                return;
            }

            if (txtLogin.Text == "admin" && txtPassword.Password == "admin123")
            {
                MainWindow mainWindow = new MainWindow(txtLogin.Text);
                mainWindow.Show();
                this.Close();
            }
            else
            {
                lblError.Text = "Неверный логин или пароль!";
                txtPassword.Password = "";
                txtLogin.Focus();
            }
        }
    }
}