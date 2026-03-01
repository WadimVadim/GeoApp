using geoApp.Model;
using geoApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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
using System.Windows.Shapes;

namespace geoApp
{
    /// <summary>
    /// Логика взаимодействия для WindowCustomersList.xaml
    /// </summary>
    public partial class WindowCustomersList : Window
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();
        public ObservableCollection<Customer> customers = dataBaseHelper.GetCustomers();
        public WindowCustomersList()
        {
            InitializeComponent();

            CustomersListBox.ItemsSource = customers;
        }

        private void AddClick(object sender, RoutedEventArgs e)
        {
            WindowAdd windowAdd = new WindowAdd("Customer");
            windowAdd.Show();
            this.Close();
        }

        private void EditClick(object sender, RoutedEventArgs e)
        {
            if (CustomersListBox.SelectedIndex != -1)
            {
                WindowEdit windowEdit = new WindowEdit("Customer", customers[CustomersListBox.SelectedIndex].Id);
                windowEdit.Show();
                this.Close();
            }
        }

        private void DeleteClick(object sender, RoutedEventArgs e)
        {
            if (CustomersListBox.SelectedIndex != -1)
            {
                dataBaseHelper.DeleteValue("Customer", customers[CustomersListBox.SelectedIndex].Id);
                customers.RemoveAt(CustomersListBox.SelectedIndex);
                MessageBox.Show("Успешно удалено.");
            }
        }

        private void BackClick(object sender, RoutedEventArgs e)
        {
            PanelAdmin panelAdmin = new PanelAdmin();
            panelAdmin.Show();
            this.Close();
        }
    }
}
