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
    /// Interaction logic for Admin_Panel.xaml
    /// </summary>
    public partial class Admin_Panel : Page
    {
        public Admin_Panel()
        {
            InitializeComponent();
            load();
        }

        private void load()
        {
            using (ShopEntities s = new ShopEntities())
            {
                var se = s.Producttts.ToList();
                dgProducts.ItemsSource = se;
            }
        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            using (ShopEntities s = new ShopEntities())
            {
                Producttt p = new Producttt
                {
                    name = txtAdminName.Text,
                    price = decimal.TryParse(txtAdminPrice.Text, out decimal price) ? price : 0,
                    category = txtAdminCategory.Text
                };
                s.Producttts.Add(p);
                s.SaveChanges();
                load();
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            var s = dgProducts.SelectedItem as Producttt;
            using(ShopEntities ss = new ShopEntities())
            {
                var se = ss.Producttts.FirstOrDefault(x => x.Id == s.Id);

                if(se != null)
                {
                  se.name = txtAdminName.Text;
                    se.price = decimal.TryParse(txtAdminPrice.Text, out decimal price) ? price : se.price;
                    se.category = txtAdminCategory.Text;
                    ss.SaveChanges();
                }

                load();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var s = dgProducts.SelectedItem as Producttt;
            using (ShopEntities ss = new ShopEntities())
            {
                var se = ss.Producttts.FirstOrDefault(x => x.Id == s.Id);
                if (se != null)
                {
                    ss.Producttts.Remove(se);
                    ss.SaveChanges();
                }
                load();
            }
        }
    }
}
