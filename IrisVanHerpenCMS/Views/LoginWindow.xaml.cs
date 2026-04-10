using System.Windows;
using System.Windows.Input;
using IrisVanHerpenCMS.Models;
using IrisVanHerpenCMS.Services;

namespace IrisVanHerpenCMS.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 1) DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                AttemptLogin();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            AttemptLogin();
        }

        private void AttemptLogin()
        {
            bool valid = true;

            UsernameError.Visibility = Visibility.Collapsed;
            PasswordError.Visibility = Visibility.Collapsed;
            LoginError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                UsernameError.Text = "Username is required.";
                UsernameError.Visibility = Visibility.Visible;
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                PasswordError.Text = "Password is required.";
                PasswordError.Visibility = Visibility.Visible;
                valid = false;
            }

            if (!valid) return;

            var users = DataService.LoadUsers();
            var user = users.Find(u =>
                u.Username == UsernameTextBox.Text.Trim() &&
                u.Password == PasswordBox.Password);

            if (user == null)
            {
                LoginError.Text = "Invalid username or password. Please try again.";
                LoginError.Visibility = Visibility.Visible;
                PasswordBox.Clear();
                return;
            }

            App.CurrentUser = user;

            var mainWindow = new MainWindow();
            mainWindow.Show();
            Hide();
        }
    }
}
