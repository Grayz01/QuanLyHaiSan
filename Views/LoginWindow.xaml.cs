using System.Windows;
using System.Windows.Input;
using QLHaiSan.Services;

namespace QLHaiSan.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _authService;

        public LoginWindow()
        {
            InitializeComponent();
            _authService = new AuthService();

            // Load saved credentials if exists
            LoadSavedCredentials();

            // Focus vào textbox username hoặc password
            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                txtUsername.Focus();
            }
            else
            {
                txtPassword.Focus();
            }
        }

        private void LoadSavedCredentials()
        {
            var savedCredentials = _authService.LoadCredentials();
            if (savedCredentials != null)
            {
                txtUsername.Text = savedCredentials.Username;
                txtPassword.Password = savedCredentials.Password;
                chkRememberMe.IsChecked = true;
            }
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            PerformLogin();
        }

        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            // Cho phép nhấn Enter để đăng nhập
            if (e.Key == Key.Enter)
            {
                PerformLogin();
            }
        }

        private void PerformLogin()
        {
            string username = txtUsername.Text;
            string password = txtPassword.Password;
            bool rememberMe = chkRememberMe.IsChecked ?? false;

            if (_authService.Login(username, password))
            {
                // Lưu hoặc xóa thông tin đăng nhập
                _authService.SaveCredentials(username, password, rememberMe);

                // Đăng nhập thành công
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                // Đăng nhập thất bại
                txtError.Text = "Tên đăng nhập hoặc mật khẩu không đúng!";
                txtError.Visibility = Visibility.Visible;
                txtPassword.Password = "";
                txtPassword.Focus();
            }
        }
    }
}