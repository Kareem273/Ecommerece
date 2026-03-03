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
    /// Interaction logic for ViewPage.xaml
    /// </summary>
    public partial class ViewPage : Page
    {
        EcommerecedbContext db = new EcommerecedbContext();
        public ViewPage()
        {
            InitializeComponent();
        }
        int ID = 0;
        public ViewPage(int id)
        {
            ID = id;
            InitializeComponent();
            var product = db.Products.Where(p => p.Id == id).FirstOrDefault();
            PName.Text = product.Name;
            PID.Text = product.Id.ToString();
            Quan.Text = product.Quantity.ToString();
            Price.Text = product.Price.ToString();
            Description.Text = product.Description;
            Category.Text = product.Category.ToString();
        }

        private void PlistClick(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new BookListPage());
        }

        private void UpdateClick(object sender, RoutedEventArgs e)
        {
            var pro = db.Products.FirstOrDefault(p => p.Id == ID);
            if (string.IsNullOrEmpty(PName.Text))
            {
                MessageBox.Show("Enter A Name Before Updating");
            }
            else
            {
                pro.Name = PName.Text;
                db.Products.Update(pro);
                db.SaveChanges();
                MessageBox.Show("Updated Succesfully");
            }
        }
    }
}
