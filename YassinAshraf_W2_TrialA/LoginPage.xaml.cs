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
using YassinAshraf_W2_TrialA.Models;

namespace YassinAshraf_W2_TrialA
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        EcommerecedbContext db = new EcommerecedbContext();
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Email.Text) || string.IsNullOrEmpty(Password.Password))
            {
                MessageBox.Show("Please Fill In All Fields Before Logging in", "Alert", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                if (db.Users.Where(u => u.Email == Email.Text&&u.Password==Password.Password).FirstOrDefault() != null)
                {
                    MessageBox.Show("Logged in successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.Navigate(new BookListPage());
                }
                else
                {
                    MessageBox.Show("Email or Password are Wrong", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void SignUpClick(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SignUpPage());
        }
    }
}
