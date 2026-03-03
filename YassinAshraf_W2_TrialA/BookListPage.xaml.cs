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
    /// Interaction logic for BookListPage.xaml
    /// </summary>
    public partial class BookListPage : Page
    {
        EcommerecedbContext db = new EcommerecedbContext();
        public BookListPage()
        {
            InitializeComponent();
            DGProducts.ItemsSource = db.Products.Select(e => new
            {
                e.Id,
                e.Name,
                e.Price,
                e.Category,
               e.Quantity,
                e.Description}).ToList();
        }

        private void ViewClick(object sender, RoutedEventArgs e)
        {
            if (db.Products.Where(p => p.Id == int.Parse(ID.Text)) != null)
            {
                NavigationService.Navigate(new ViewPage(int.Parse(ID.Text)));
            }
            else
            {
                MessageBox.Show("Product Not Found", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RemoveClick(object sender, RoutedEventArgs e)
        {
            var unwantedProduct = db.Products.Where(p => p.Id == int.Parse(ID.Text)).FirstOrDefault();
            if (unwantedProduct != null) {
            db.Products.Remove(unwantedProduct);
                db.SaveChanges();
            }
            else
            {
                MessageBox.Show("Product not Found!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ReloadClick(object sender, RoutedEventArgs e)
        {
            DGProducts.ItemsSource = db.Products.Select(e => new
            {
                e.Id,
                e.Name,
                e.Price,
                e.Category,
                e.Quantity,
                e.Description
            }).ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DGProducts.ItemsSource = db.Products.Select(e => new
            {
                e.Id,
                e.Name,
                e.Price,
                e.Category,
                e.Quantity,
                e.Description
            }).Where(e=>e.Id==int.Parse(ID.Text)).ToList();
        }

        private void DGProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }
    }
}
