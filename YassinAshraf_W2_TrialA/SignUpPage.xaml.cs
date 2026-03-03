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
    /// Interaction logic for SignUpPage.xaml
    /// </summary>
    public partial class SignUpPage : Page
    {
        EcommerecedbContext db = new EcommerecedbContext();
        public SignUpPage()
        {
            InitializeComponent();
        }

        private void SignUpClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(FullName.Text) || string.IsNullOrEmpty(Email.Text) || string.IsNullOrEmpty(Password.Password) || string.IsNullOrEmpty(ConfirmPassword.Password))
            {
                MessageBox.Show("Please Fill in all fields before Signing up", "Alert", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                if (Password.Password == ConfirmPassword.Password)
                {
                    if (db.Users.Where(u => u.Email == Email.Text).FirstOrDefault() == null)
                    {
                        User user = new User();
                        user.Email = Email.Text;
                        user.Password = Password.Password;
                        user.FullName = FullName.Text;
                        user.Role = "Customer";
                        db.Users.Add(user);
                        db.SaveChanges();
                        MessageBox.Show("Signed Up Successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        NavigationService.Navigate(new LoginPage());
                    }
                    else
                    {
                        MessageBox.Show("Email Already Registered!", "Information", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        NavigationService.Navigate(new LoginPage());
                    }
                }
                else
                {
                    MessageBox.Show("Passwords do NOT match!", "Alert", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
        private void LoginClick(object sender,RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}
