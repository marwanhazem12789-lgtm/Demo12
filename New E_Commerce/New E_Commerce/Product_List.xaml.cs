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

namespace New_E_Commerce
{
    /// <summary>
    /// Interaction logic for Product_List.xaml
    /// </summary>
    public partial class Product_List : Page
    {
        public Product_List()
        {
            InitializeComponent();
        }
        public Product_List(List<Producttt> p)
        {
            InitializeComponent();
            lspp.ItemsSource = p;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var se = lspp.SelectedItem as Producttt;
            using (ShopEntities s = new ShopEntities())
            {
                this.NavigationService.Navigate(new Book_Details(se));
            }
        }
    }
}
