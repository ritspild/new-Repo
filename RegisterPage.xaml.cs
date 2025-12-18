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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DentalClinic
{
    /// <summary>
    /// Interaction logic for RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {

        }
        private void FullNameTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (FullNameTextBox.Text == "Full Name")
            {
                FullNameTextBox.Text = "";
                FullNameTextBox.Foreground = Brushes.Black;
            }
        }
        private void FullNameTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                FullNameTextBox.Text = "Full Name";
                FullNameTextBox.Foreground = Brushes.Gray;
            }
        }
        private void ClinicNameTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (ClinicNameTextBox.Text == "Clinic Name")
            {
                ClinicNameTextBox.Text = "";
                ClinicNameTextBox.Foreground = Brushes.Black;
            }
        }
        private void ClinicNameTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ClinicNameTextBox.Text))
            {
                ClinicNameTextBox.Text = "Clinic Name";
                ClinicNameTextBox.Foreground = Brushes.Gray;
            }
        }
        private void UserNameTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (UsernameTextBox.Text == "Username")
            {
                UsernameTextBox.Text = "";
                UsernameTextBox.Foreground = Brushes.Black;
            }
        }
        private void UserNameTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                UsernameTextBox.Text = "Username";
                UsernameTextBox.Foreground = Brushes.Gray;
            }
        }
        private void EmailTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (EmailTextBox.Text == "Email")
            {
                EmailTextBox.Text = "";
                EmailTextBox.Foreground = Brushes.Black;
            }
        }
        private void EmailTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                EmailTextBox.Text = "Email";
                EmailTextBox.Foreground = Brushes.Gray;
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
        private void ConfirmPasswordBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (ConfirmPasswordBox.Password.Length == 0)
                ConfirmPasswordPlaceholder.Visibility = Visibility.Hidden;
        }

        private void ConfirmPasswordBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (ConfirmPasswordBox.Password.Length == 0)
                ConfirmPasswordPlaceholder.Visibility = Visibility.Visible;
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ConfirmPasswordPlaceholder.Visibility =
                ConfirmPasswordBox.Password.Length == 0 ? Visibility.Visible : Visibility.Hidden;
        }


        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            (Application.Current.MainWindow as MainWindow)?.NavigateToLogin();
        }
    }
}
