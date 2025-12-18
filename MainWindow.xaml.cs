using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DentalClinic
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void UsernameBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (UsernameBox.Text == "Username")
            {
                UsernameBox.Text = "";
                UsernameBox.Foreground = Brushes.Black;
            }
        }
        private void UsernameBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameBox.Text))
            {
                UsernameBox.Text = "Username";
                UsernameBox.Foreground = Brushes.Gray;
            }
        }
        private void PasswordBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (PasswordBox.Password.Length == 0)
                PasswordPlaceholder.Visibility = Visibility.Hidden;
        }

        private void PasswordBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (PasswordBox.Password.Length == 0)
                PasswordPlaceholder.Visibility = Visibility.Visible;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordPlaceholder.Visibility =
                PasswordBox.Password.Length == 0 ? Visibility.Visible : Visibility.Hidden;
        }
        private void Input_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Login_Click(null, null);   // Perform login
            }
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;


            // Simple login demo logic
            if (username == "admin" && password == "1234")
            {                                                                                                                                                                                   
                ErrorMessage.Visibility = Visibility.Collapsed;
                DashboardWindow login = new DashboardWindow(this);
                login.Show();
                this.Hide();
                UsernameBox.Text = "Username";
                UsernameBox.Foreground = Brushes.Gray;              
                PasswordBox.Clear();
                PasswordPlaceholder.Visibility = Visibility.Visible;
                ErrorMessage.Visibility = Visibility.Collapsed;
            }
            else
            {
                ErrorMessage.Visibility = Visibility.Visible;
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            LoginGrid.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new RegisterPage());            
        }
        public void NavigateToLogin()
        {
            MainFrame.Visibility = Visibility.Collapsed;   // hide frame
            LoginGrid.Visibility = Visibility.Visible;     // show login UI 
        }
    }
}
