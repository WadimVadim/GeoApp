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
using System.Windows.Navigation;
using System.Windows.Shapes;
using geoApp.Model;
using geoApp.Services;

namespace geoApp.UserControls
{
    /// <summary>
    /// Логика взаимодействия для AddCustomer.xaml
    /// </summary>
    public partial class AddCustomer : UserControl
    {
        public static DataBaseHelper dataBaseHelper = new DataBaseHelper();
        public int? Id;  
        public AddCustomer(int? id = null)
        {
            InitializeComponent();

            Id = id;

            if (id.HasValue)
            {
                ObservableCollection<Customer> customers = dataBaseHelper.GetCustomers();
                var SelectedCustomer = customers.FirstOrDefault(x => x.Id == id.Value);

                if (SelectedCustomer != null)
                {
                    NameBox.Text = SelectedCustomer.Name;
                    NumberPhoneBox.Text = SelectedCustomer.NumberPhone;
                    EmailBox.Text = SelectedCustomer.Email;
                }
            }
        }

        private void SaveClick(object sender, RoutedEventArgs e)
        {
            if (NameBox.Text != "" && NumberPhoneBox.Text != "" && EmailBox.Text != "")
            {
                if (Id.HasValue)
                {
                    dataBaseHelper.EditCustomer(Id.Value, NameBox.Text, NumberPhoneBox.Text, EmailBox.Text);
                    
                }
                else
                {
                    dataBaseHelper.AddCustomer(NameBox.Text, NumberPhoneBox.Text, EmailBox.Text);
                }

                MessageBox.Show("Успешно сохранено.");
            }
        }

        private void BackClick(object sender, RoutedEventArgs e)
        {
            WindowCustomersList windowCustomersList = new WindowCustomersList();
            windowCustomersList.Show();
            Window parentWindow = Window.GetWindow(this);
            if (parentWindow != null)
            {
                parentWindow.Close();
            }
        }
    }
}
