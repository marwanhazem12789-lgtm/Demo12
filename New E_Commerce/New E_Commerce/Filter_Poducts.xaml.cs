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
    /// Interaction logic for Filter_Poducts.xaml
    /// </summary>
    public partial class Filter_Poducts : Page
    {
        Producttt p;
        public Filter_Poducts()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            using (ShopEntities s = new ShopEntities()) 
            {
                var se = s.Producttts.AsQueryable();
                if (cmbCategory.SelectedItem is ComboBox ss)
                {
                    if (ss.SelectedItem == "Mobiles")
                    {
                        se = se.Where(x => x.category == "Mobiles");
                    }
                    else if (ss.SelectedItem == "Laptops")
                    {
                        se = se.Where(x => x.category == "Laptops");
                    }
                    else
                    {
                        MessageBox.Show("Please select a category.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }

                if(ch.IsChecked == true)
                {
                    se = se.Where(x => x.price < 48000);
                }
                if(o1.IsChecked == true)
                {
                    se = se.OrderBy(x => x.price);
                }
                else if(o2.IsChecked == true)
                {
                    se = se.OrderByDescending(x => x.name);
                }
                var sss = se.ToList();
                this.NavigationService.Navigate(new Product_List(sss));
            }
           

        }
    }
}
